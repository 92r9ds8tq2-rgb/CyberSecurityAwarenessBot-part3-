using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FinalCyberSecurityBot
{
    public partial class Form1 : Form
    {
        private readonly ChatbotEngine bot = new ChatbotEngine();
        private readonly TaskRepository taskRepository = new TaskRepository();
        private readonly ActivityLogService activityLog = new ActivityLogService();
        private readonly QuizService quizService = new QuizService();

        public Form1()
        {
            InitializeComponent();

            rtbChat.AppendText("Welcome to the Cybersecurity Awareness Bot!\n");
            rtbChat.AppendText("Type your message below, or use the Tasks, Quiz, and Activity Log tabs.\n\n");

            activityLog.Add("Application Started");
            InitialiseDatabase();
            RefreshTasks();
            RefreshActivityLog();
        }

        private void InitialiseDatabase()
        {
            try
            {
                taskRepository.EnsureDatabase();
                lblDbStatus.Text = "MySQL connected. Tasks are being stored in the cybersecurity_bot database.";
                activityLog.Add("MySQL Task Table Checked");
            }
            catch (Exception ex)
            {
                lblDbStatus.Text = "MySQL is not connected yet. Create the database with DatabaseScripts\\cybersecurity_bot.sql and check the connection string in TaskRepository.cs.";
                rtbChat.AppendText($"Bot: Task storage needs MySQL setup before tasks can be saved. Details: {ex.Message}\n\n");
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string userInput = txtUserInputControl.Text.Trim();
            if (string.IsNullOrWhiteSpace(userInput))
            {
                return;
            }

            AppendChat($"You: {userInput}");
            HandleChatInput(userInput);
            txtUserInputControl.Clear();
        }

        private void HandleChatInput(string userInput)
        {
            ChatIntent intent = bot.DetectIntent(userInput);

            switch (intent)
            {
                case ChatIntent.AddTask:
                    activityLog.Add("NLP Action Recognised: Add Task");
                    tabMain.SelectedTab = tabTasks;
                    string taskTitle = ExtractTaskTitle(userInput);
                    if (!string.IsNullOrWhiteSpace(taskTitle))
                    {
                        txtTaskTitle.Text = taskTitle;
                        txtTaskDescription.Text = $"Cybersecurity task created from chat: {taskTitle}";
                        if (AddTaskFromFields())
                        {
                            AppendChat($"Bot: I added the task '{taskTitle}'.");
                        }
                    }
                    else
                    {
                        AppendChat("Bot: Sure. Add the task title and description in the Tasks tab, then press Add Task.");
                    }
                    break;

                case ChatIntent.SetReminder:
                    activityLog.Add("NLP Action Recognised: Set Reminder");
                    tabMain.SelectedTab = tabTasks;
                    chkReminder.Checked = true;
                    dtpReminder.Value = ExtractReminderDate(userInput);
                    string reminderTitle = ExtractTaskTitle(userInput);
                    if (!string.IsNullOrWhiteSpace(reminderTitle))
                    {
                        txtTaskTitle.Text = reminderTitle;
                        txtTaskDescription.Text = $"Reminder created from chat: {reminderTitle}";
                        if (AddTaskFromFields())
                        {
                            AppendChat($"Bot: Reminder created for '{reminderTitle}' on {dtpReminder.Value:yyyy-MM-dd HH:mm}.");
                        }
                    }
                    else
                    {
                        AppendChat("Bot: I opened the task reminder form. Add the reminder title, then press Add Task.");
                    }
                    break;

                case ChatIntent.StartQuiz:
                    activityLog.Add("NLP Action Recognised: Start Quiz");
                    StartQuiz();
                    AppendChat("Bot: Starting the cybersecurity quiz. Answer the question in the Quiz tab.");
                    break;

                case ChatIntent.ShowActivityLog:
                    activityLog.Add("NLP Action Recognised: Show Activity Log");
                    tabMain.SelectedTab = tabActivity;
                    RefreshActivityLog();
                    AppendChat("Bot: Here are the most recent actions in the Activity Log tab.");
                    break;

                default:
                    AppendChat($"Bot: {bot.GetResponse(userInput)}");
                    break;
            }

            RefreshActivityLog();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "greeting.wav");

                if (!File.Exists(soundPath))
                {
                    MessageBox.Show(
                        $"Audio file missing!\n\nPlease make sure your 'greeting.wav' file is inside a folder named 'Assets' at this exact path:\n\n{soundPath}",
                        "File Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                using SoundPlayer player = new SoundPlayer(soundPath);
                player.Play();
                activityLog.Add("Voice Greeting Played");
                RefreshActivityLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Audio Error: {ex.Message}", "Playback Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            AddTaskFromFields();
        }

        private bool AddTaskFromFields()
        {
            string title = txtTaskTitle.Text.Trim();
            string description = txtTaskDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a task title.", "Missing Task Title", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                description = "Cybersecurity task";
            }

            TaskItem task = new TaskItem
            {
                Title = title,
                Description = description,
                ReminderDate = chkReminder.Checked ? dtpReminder.Value : null,
                IsCompleted = false
            };

            try
            {
                taskRepository.Add(task);
                activityLog.Add($"Task Added: {title}");
                if (task.ReminderDate.HasValue)
                {
                    activityLog.Add($"Reminder Created: {title} ({task.ReminderDate.Value:yyyy-MM-dd HH:mm})");
                }

                txtTaskTitle.Clear();
                txtTaskDescription.Clear();
                chkReminder.Checked = false;
                RefreshTasks();
                RefreshActivityLog();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save the task to MySQL.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            TaskItem? task = SelectedTask();
            if (task == null)
            {
                MessageBox.Show("Please select a task first.", "No Task Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                taskRepository.MarkCompleted(task.Id);
                activityLog.Add($"Task Completed: {task.Title}");
                RefreshTasks();
                RefreshActivityLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update the task in MySQL.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            TaskItem? task = SelectedTask();
            if (task == null)
            {
                MessageBox.Show("Please select a task first.", "No Task Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                taskRepository.Delete(task.Id);
                activityLog.Add($"Task Deleted: {task.Title}");
                RefreshTasks();
                RefreshActivityLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete the task from MySQL.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshTasks_Click(object sender, EventArgs e)
        {
            RefreshTasks();
        }

        private void RefreshTasks()
        {
            try
            {
                List<TaskItem> tasks = taskRepository.GetAll();
                dgvTasks.DataSource = tasks;
                if (dgvTasks.Columns["Id"] != null)
                {
                    dgvTasks.Columns["Id"].HeaderText = "ID";
                    dgvTasks.Columns["Id"].Width = 45;
                }
            }
            catch
            {
                dgvTasks.DataSource = new List<TaskItem>();
            }
        }

        private TaskItem? SelectedTask()
        {
            if (dgvTasks.CurrentRow?.DataBoundItem is TaskItem task)
            {
                return task;
            }

            return null;
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            StartQuiz();
        }

        private void StartQuiz()
        {
            quizService.Start();
            tabMain.SelectedTab = tabQuiz;
            activityLog.Add("Quiz Started");
            ShowCurrentQuestion();
            RefreshActivityLog();
        }

        private void btnSubmitAnswer_Click(object sender, EventArgs e)
        {
            int selectedIndex = SelectedAnswerIndex();
            if (selectedIndex < 0)
            {
                MessageBox.Show("Please select an answer.", "No Answer Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool isCorrect = quizService.SubmitAnswer(selectedIndex, out string explanation);
            lblQuizFeedback.Text = $"{(isCorrect ? "Correct!" : "Incorrect.")} {explanation}";

            if (quizService.IsFinished)
            {
                lblQuestion.Text = "Quiz complete.";
                rbOption1.Visible = false;
                rbOption2.Visible = false;
                rbOption3.Visible = false;
                lblQuizScore.Text = $"Final Score: {quizService.CorrectAnswers}/{quizService.TotalQuestions}\n{quizService.GetPerformanceMessage()}";
                activityLog.Add($"Quiz Completed: Score {quizService.CorrectAnswers}/{quizService.TotalQuestions}");
                RefreshActivityLog();
            }
            else
            {
                ShowCurrentQuestion();
            }
        }

        private void ShowCurrentQuestion()
        {
            QuizQuestion? question = quizService.CurrentQuestion();
            if (question == null)
            {
                return;
            }

            lblQuestion.Text = $"Question {quizService.CurrentIndex + 1} of {quizService.TotalQuestions}: {question.Question}";
            RadioButton[] buttons = { rbOption1, rbOption2, rbOption3 };
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Checked = false;
                buttons[i].Visible = i < question.Options.Count;
                buttons[i].Text = i < question.Options.Count ? question.Options[i] : string.Empty;
            }

            lblQuizScore.Text = $"Score: {quizService.CorrectAnswers}/{quizService.TotalQuestions}";
        }

        private int SelectedAnswerIndex()
        {
            if (rbOption1.Checked)
            {
                return 0;
            }

            if (rbOption2.Checked)
            {
                return 1;
            }

            if (rbOption3.Checked)
            {
                return 2;
            }

            return -1;
        }

        private void btnRefreshActivity_Click(object sender, EventArgs e)
        {
            RefreshActivityLog();
        }

        private void RefreshActivityLog()
        {
            lstActivity.Items.Clear();
            foreach (string entry in activityLog.GetRecent())
            {
                lstActivity.Items.Add(entry);
            }
        }

        private void txtUserInputControl_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSendControl.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private string ExtractTaskTitle(string input)
        {
            string text = bot.CleanInput(input);
            string[] phrases = { "remind me to", "add a task to", "add task to", "add a task", "add task", "create a reminder to", "create reminder to", "create a task to", "create task to", "set a reminder to", "set reminder to", "task to" };

            foreach (string phrase in phrases)
            {
                int index = text.IndexOf(phrase, StringComparison.Ordinal);
                if (index >= 0)
                {
                    string title = text.Substring(index + phrase.Length).Trim();
                    title = Regex.Replace(title, @"\b(today|tomorrow|for today|for tomorrow|on \d{4}-\d{2}-\d{2})\b", string.Empty).Trim();
                    return ToTitleCase(title);
                }
            }

            return string.Empty;
        }

        private DateTime ExtractReminderDate(string input)
        {
            string text = bot.CleanInput(input);
            if (text.Contains("tomorrow"))
            {
                return DateTime.Now.Date.AddDays(1).AddHours(9);
            }

            if (text.Contains("today"))
            {
                return DateTime.Now.AddHours(1);
            }

            Match dateMatch = Regex.Match(text, @"\b\d{4}-\d{2}-\d{2}\b");
            if (dateMatch.Success && DateTime.TryParse(dateMatch.Value, out DateTime parsedDate))
            {
                return parsedDate.Date.AddHours(9);
            }

            return DateTime.Now.Date.AddDays(1).AddHours(9);
        }

        private static string ToTitleCase(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value);
        }

        private void AppendChat(string message)
        {
            rtbChat.AppendText($"{message}\n\n");
            rtbChat.SelectionStart = rtbChat.Text.Length;
            rtbChat.ScrollToCaret();
        }
    }
}

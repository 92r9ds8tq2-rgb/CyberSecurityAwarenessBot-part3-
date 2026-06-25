using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalCyberSecurityBot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer _components = null;
        private RichTextBox rtbChat;
        private TextBox txtUserInputControl;
        private Button btnSendControl;
        private Button btnPlayControl;
        private Label lblAscii;
        private TabControl tabMain;
        private TabPage tabTasks;
        private TabPage tabQuiz;
        private TabPage tabActivity;
        private TextBox txtTaskTitle;
        private TextBox txtTaskDescription;
        private DateTimePicker dtpReminder;
        private CheckBox chkReminder;
        private Button btnAddTask;
        private Button btnCompleteTask;
        private Button btnDeleteTask;
        private Button btnRefreshTasks;
        private DataGridView dgvTasks;
        private Label lblDbStatus;
        private Label lblQuestion;
        private RadioButton rbOption1;
        private RadioButton rbOption2;
        private RadioButton rbOption3;
        private Button btnStartQuiz;
        private Button btnSubmitAnswer;
        private Label lblQuizFeedback;
        private Label lblQuizScore;
        private ListBox lstActivity;
        private Button btnRefreshActivity;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (_components != null))
            {
                _components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            rtbChat = new RichTextBox();
            txtUserInputControl = new TextBox();
            btnSendControl = new Button();
            btnPlayControl = new Button();
            lblAscii = new Label();
            tabMain = new TabControl();
            tabTasks = new TabPage();
            tabQuiz = new TabPage();
            tabActivity = new TabPage();
            txtTaskTitle = new TextBox();
            txtTaskDescription = new TextBox();
            dtpReminder = new DateTimePicker();
            chkReminder = new CheckBox();
            btnAddTask = new Button();
            btnCompleteTask = new Button();
            btnDeleteTask = new Button();
            btnRefreshTasks = new Button();
            dgvTasks = new DataGridView();
            lblDbStatus = new Label();
            lblQuestion = new Label();
            rbOption1 = new RadioButton();
            rbOption2 = new RadioButton();
            rbOption3 = new RadioButton();
            btnStartQuiz = new Button();
            btnSubmitAnswer = new Button();
            lblQuizFeedback = new Label();
            lblQuizScore = new Label();
            lstActivity = new ListBox();
            btnRefreshActivity = new Button();
            tabMain.SuspendLayout();
            tabTasks.SuspendLayout();
            tabQuiz.SuspendLayout();
            tabActivity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            SuspendLayout();

            BackColor = Color.Black;
            ClientSize = new Size(1180, 720);
            Text = "Cybersecurity Awareness Bot";
            StartPosition = FormStartPosition.CenterScreen;

            lblAscii.Location = new Point(20, 18);
            lblAscii.ForeColor = Color.Lime;
            lblAscii.Size = new Size(520, 45);
            lblAscii.Font = new Font("Consolas", 18F, FontStyle.Bold);
            lblAscii.Text = "CYBER BOT";

            rtbChat.Location = new Point(20, 75);
            rtbChat.Size = new Size(510, 520);
            rtbChat.BackColor = Color.FromArgb(15, 15, 15);
            rtbChat.ForeColor = Color.Lime;
            rtbChat.Font = new Font("Consolas", 10F);
            rtbChat.ReadOnly = true;

            txtUserInputControl.Location = new Point(20, 615);
            txtUserInputControl.Size = new Size(330, 30);
            txtUserInputControl.BackColor = Color.FromArgb(30, 30, 30);
            txtUserInputControl.ForeColor = Color.White;
            txtUserInputControl.Font = new Font("Segoe UI", 11F);
            txtUserInputControl.KeyDown += txtUserInputControl_KeyDown;

            btnSendControl.Text = "Send";
            btnSendControl.Location = new Point(365, 615);
            btnSendControl.Size = new Size(75, 30);
            btnSendControl.Click += btnSend_Click;

            btnPlayControl.Text = "Play Greeting";
            btnPlayControl.Location = new Point(450, 615);
            btnPlayControl.Size = new Size(80, 30);
            btnPlayControl.Click += btnPlay_Click;

            tabMain.Location = new Point(550, 20);
            tabMain.Size = new Size(605, 650);
            tabMain.Controls.Add(tabTasks);
            tabMain.Controls.Add(tabQuiz);
            tabMain.Controls.Add(tabActivity);

            tabTasks.Text = "Tasks";
            tabTasks.BackColor = Color.FromArgb(25, 25, 25);
            tabTasks.Controls.Add(txtTaskTitle);
            tabTasks.Controls.Add(txtTaskDescription);
            tabTasks.Controls.Add(chkReminder);
            tabTasks.Controls.Add(dtpReminder);
            tabTasks.Controls.Add(btnAddTask);
            tabTasks.Controls.Add(btnCompleteTask);
            tabTasks.Controls.Add(btnDeleteTask);
            tabTasks.Controls.Add(btnRefreshTasks);
            tabTasks.Controls.Add(dgvTasks);
            tabTasks.Controls.Add(lblDbStatus);

            txtTaskTitle.Location = new Point(18, 18);
            txtTaskTitle.Size = new Size(260, 27);
            txtTaskTitle.PlaceholderText = "Task title";

            txtTaskDescription.Location = new Point(18, 55);
            txtTaskDescription.Size = new Size(550, 70);
            txtTaskDescription.Multiline = true;
            txtTaskDescription.PlaceholderText = "Task description";

            chkReminder.Location = new Point(18, 135);
            chkReminder.Size = new Size(140, 28);
            chkReminder.Text = "Set reminder";
            chkReminder.ForeColor = Color.White;

            dtpReminder.Location = new Point(165, 135);
            dtpReminder.Size = new Size(220, 27);
            dtpReminder.Format = DateTimePickerFormat.Custom;
            dtpReminder.CustomFormat = "yyyy-MM-dd HH:mm";

            btnAddTask.Text = "Add Task";
            btnAddTask.Location = new Point(405, 135);
            btnAddTask.Size = new Size(90, 30);
            btnAddTask.Click += btnAddTask_Click;

            btnRefreshTasks.Text = "Refresh";
            btnRefreshTasks.Location = new Point(505, 135);
            btnRefreshTasks.Size = new Size(75, 30);
            btnRefreshTasks.Click += btnRefreshTasks_Click;

            dgvTasks.Location = new Point(18, 180);
            dgvTasks.Size = new Size(562, 340);
            dgvTasks.BackgroundColor = Color.FromArgb(15, 15, 15);
            dgvTasks.ForeColor = Color.Black;
            dgvTasks.ReadOnly = true;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.MultiSelect = false;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnCompleteTask.Text = "Mark Completed";
            btnCompleteTask.Location = new Point(18, 535);
            btnCompleteTask.Size = new Size(130, 32);
            btnCompleteTask.Click += btnCompleteTask_Click;

            btnDeleteTask.Text = "Delete Task";
            btnDeleteTask.Location = new Point(160, 535);
            btnDeleteTask.Size = new Size(110, 32);
            btnDeleteTask.Click += btnDeleteTask_Click;

            lblDbStatus.Location = new Point(18, 580);
            lblDbStatus.Size = new Size(560, 45);
            lblDbStatus.ForeColor = Color.LightGray;

            tabQuiz.Text = "Quiz";
            tabQuiz.BackColor = Color.FromArgb(25, 25, 25);
            tabQuiz.Controls.Add(lblQuestion);
            tabQuiz.Controls.Add(rbOption1);
            tabQuiz.Controls.Add(rbOption2);
            tabQuiz.Controls.Add(rbOption3);
            tabQuiz.Controls.Add(btnStartQuiz);
            tabQuiz.Controls.Add(btnSubmitAnswer);
            tabQuiz.Controls.Add(lblQuizFeedback);
            tabQuiz.Controls.Add(lblQuizScore);

            lblQuestion.Location = new Point(20, 30);
            lblQuestion.Size = new Size(540, 85);
            lblQuestion.ForeColor = Color.White;
            lblQuestion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuestion.Text = "Press Start Quiz to begin.";

            rbOption1.Location = new Point(30, 135);
            rbOption1.Size = new Size(520, 32);
            rbOption1.ForeColor = Color.White;
            rbOption2.Location = new Point(30, 175);
            rbOption2.Size = new Size(520, 32);
            rbOption2.ForeColor = Color.White;
            rbOption3.Location = new Point(30, 215);
            rbOption3.Size = new Size(520, 32);
            rbOption3.ForeColor = Color.White;

            btnStartQuiz.Text = "Start Quiz";
            btnStartQuiz.Location = new Point(30, 275);
            btnStartQuiz.Size = new Size(110, 34);
            btnStartQuiz.Click += btnStartQuiz_Click;

            btnSubmitAnswer.Text = "Submit Answer";
            btnSubmitAnswer.Location = new Point(155, 275);
            btnSubmitAnswer.Size = new Size(125, 34);
            btnSubmitAnswer.Click += btnSubmitAnswer_Click;

            lblQuizFeedback.Location = new Point(30, 330);
            lblQuizFeedback.Size = new Size(530, 120);
            lblQuizFeedback.ForeColor = Color.Lime;
            lblQuizFeedback.Font = new Font("Segoe UI", 10F);

            lblQuizScore.Location = new Point(30, 470);
            lblQuizScore.Size = new Size(530, 50);
            lblQuizScore.ForeColor = Color.LightGray;
            lblQuizScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            tabActivity.Text = "Activity Log";
            tabActivity.BackColor = Color.FromArgb(25, 25, 25);
            tabActivity.Controls.Add(lstActivity);
            tabActivity.Controls.Add(btnRefreshActivity);

            lstActivity.Location = new Point(20, 25);
            lstActivity.Size = new Size(550, 530);
            lstActivity.Font = new Font("Consolas", 10F);

            btnRefreshActivity.Text = "Refresh Log";
            btnRefreshActivity.Location = new Point(20, 570);
            btnRefreshActivity.Size = new Size(110, 32);
            btnRefreshActivity.Click += btnRefreshActivity_Click;

            Controls.Add(lblAscii);
            Controls.Add(rtbChat);
            Controls.Add(txtUserInputControl);
            Controls.Add(btnSendControl);
            Controls.Add(btnPlayControl);
            Controls.Add(tabMain);

            tabMain.ResumeLayout(false);
            tabTasks.ResumeLayout(false);
            tabTasks.PerformLayout();
            tabQuiz.ResumeLayout(false);
            tabActivity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

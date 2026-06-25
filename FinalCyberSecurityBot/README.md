# Cybersecurity Awareness Bot - Part 3

Windows Forms cybersecurity awareness chatbot for the POE Part 3 requirements.

## Student

ST10482884 SIVIWE MATYILA

## Project Type

- GUI application using Windows Forms
- .NET 8 Windows target
- Voice greeting retained through `Assets/greeting.wav`

## Part 1 and Part 2 Features Retained

- Voice greeting button
- Cybersecurity chatbot responses
- Keyword recognition for password safety, phishing, privacy, scams, and public Wi-Fi
- Conversation flow through the chat window
- Error handling for missing audio and database issues
- GUI interface

## Part 3 Features Added

### Task Assistant with Reminders

The Tasks tab lets the user:

- Add cybersecurity tasks
- Enter task descriptions
- Set optional reminder dates
- View stored tasks in a DataGridView
- Mark tasks as completed
- Delete tasks

Tasks are stored in a MySQL table named `cybersecurity_tasks`.

### Cybersecurity Quiz Game

The Quiz tab includes 12 cybersecurity questions. The quiz covers:

- Password safety
- Phishing
- Safe browsing
- Social engineering
- Privacy protection

The quiz shows one question at a time, gives immediate feedback, tracks correct answers, and displays a final performance message.

### NLP Simulation

The chatbot recognises natural language variations such as:

- `Add a task`
- `Create a reminder`
- `Remind me to update my password`
- `Set a reminder for tomorrow`
- `Start quiz`
- `Show activity log`
- `What have you done for me?`

The NLP simulation uses `ToLower()`, `Contains()`, basic string parsing, and regular expressions for simple date detection.

### Activity Log

The Activity Log tab records important actions including:

- Task creation
- Task completion
- Task deletion
- Reminder creation
- Quiz start
- Quiz completion
- NLP-recognised actions
- Voice greeting playback

The log displays the most recent actions with timestamps.

## MySQL Setup

1. Install and start MySQL Server if it is not already running.
2. The app will automatically create the `cybersecurity_bot` database and `cybersecurity_tasks` table when it starts.
3. You can also run `DatabaseScripts/cybersecurity_bot.sql` manually in MySQL Workbench.
4. Check the connection string in `TaskRepository.cs`:

```csharp
server=localhost;port=3306;database=cybersecurity_bot;user id=root;password=;SslMode=none;
```

If your MySQL password is not blank, update the `password=` value before running the app.

## How to Run

1. Open the project folder in Visual Studio.
2. Restore NuGet packages.
3. Make sure MySQL is running.
4. Start the Windows Forms app.

## Presentation Checklist

The YouTube presentation should explain:

- Code structure
- GUI design
- MySQL database integration
- Task assistant and reminders
- Quiz functionality
- NLP simulation
- Activity log
- Cybersecurity awareness features

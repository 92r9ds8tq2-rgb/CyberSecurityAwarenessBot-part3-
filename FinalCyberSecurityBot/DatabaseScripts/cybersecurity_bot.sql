CREATE DATABASE IF NOT EXISTS cybersecurity_bot;

USE cybersecurity_bot;

CREATE TABLE IF NOT EXISTS cybersecurity_tasks (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(150) NOT NULL,
    description TEXT NOT NULL,
    reminder_date DATETIME NULL,
    is_completed TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Create database
CREATE DATABASE IF NOT EXISTS todo_db;
USE todo_db;

-- Create todos table
CREATE TABLE IF NOT EXISTS todos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    is_completed BOOLEAN NOT NULL DEFAULT FALSE,
    created_at DATETIME NOT NULL
);

-- Insert sample data (optional)
INSERT INTO todos (title, is_completed, created_at) VALUES 
('Learn ASP.NET Core MVC', FALSE, NOW()),
('Set up Dapper ORM', FALSE, NOW()),
('Create MySQL database', TRUE, NOW());

CREATE TABLE students 
(
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    birth_date DATE NOT NULL,
    created_at TIMESTAMP DEFAULT NOW()
);
CREATE TABLE courses 
(
    id SERIAL PRIMARY KEY,
    title VARCHAR(150) NOT NULL,
    price DECIMAL(10,2) NOT NULL CHECK (price >= 0),
    duration_weeks INT NOT NULL CHECK (duration_weeks > 0),
    created_at TIMESTAMP DEFAULT NOW()
);
CREATE TABLE enrollments 
(
    id SERIAL PRIMARY KEY,
    student_id INT NOT NULL REFERENCES students(id),
    course_id INT NOT NULL REFERENCES courses(id),
    enrolled_at DATE DEFAULT CURRENT_DATE,
    is_paid BOOLEAN DEFAULT FALSE,
    UNIQUE (student_id, course_id)
);
INSERT INTO students (full_name, email, birth_date, created_at)
VALUES('Alisher Karimov', 'alisher@mail.com', '2002-05-14', '2024-09-20 11:00:00'),
('Marina Ivanova', 'marina@mail.com', '2001-11-03', '2024-09-22 14:30:00'),
('Ali Karimi', 'ali.karimi@mail.com', '2003-07-18', '2024-09-25 10:15:00'),
('Maria Petrova', 'maria.petrova@mail.com', '2000-12-01', '2024-09-28 09:45:00');
INSERT INTO courses (title, price, duration_weeks, created_at)
VALUES('C# Programming', 1200.00, 10, '2024-09-01 09:00:00'),
('Java Development', 1500.00, 12, '2024-10-01 10:15:00'),
('Python Basics', 900.00, 8, '2024-08-20 08:30:00'),
('Web Development', 1300.00, 14, '2024-09-10 11:45:00'),
('Data Science', 1800.00, 16, '2024-11-05 14:20:00');
INSERT INTO enrollments (student_id, course_id, enrolled_at, is_paid)
VALUES(1, 1, '2024-10-10', true),
(2, 1, '2024-10-11', true),
(3, 2, '2024-10-12', true),
(4, 2, '2024-10-13', false),
(5, 4, '2024-10-14', true);
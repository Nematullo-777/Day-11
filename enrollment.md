# 📌 **Техническое задание: Консольное CRUD-приложение для управления учебными курсами**

---

## 🎯 **Цель проекта**

Создать консольное приложение на C# с использованием **ADO.NET** и **PostgreSQL**, которое позволяет управлять учебными курсами, студентами и их записями на курсы.
Приложение должно поддерживать **CRUD-операции**, работу с **несколькими таблицами**, **JOIN-запросы** и **аналитические SQL-запросы**.

---

## 🏗 **Архитектура проекта**

Трёхслойная архитектура:

1. **MainApp**
   Консольное меню, ввод пользователя
2. **Infrastructure**
   ADO.NET, SQL-запросы, сервисы
3. **Domain**
   PostgreSQL (3 таблицы)

---

## 🔧 **Технологии**

* C# (.NET 8+)
* ADO.NET (`Npgsql`)
* PostgreSQL
* ООП (классы, интерфейсы)
* SQL (`JOIN`, `GROUP BY`, `AVG`, `COUNT`)
* `try-catch`

---

## 📂 **Структура базы данных**

### 🧑‍🎓 **Таблица `students`**

| Поле         | Тип                 | Описание      |
| ------------ | ------------------- | ------------- |
| `id`         | SERIAL PK           | ID студента   |
| `full_name`  | VARCHAR(150)        | ФИО           |
| `email`      | VARCHAR(100) UNIQUE | Email         |
| `birth_date` | DATE                | Дата рождения |
| `created_at` | TIMESTAMP           | Дата создания |

---

### 📚 **Таблица `courses`**

| Поле             | Тип           | Описание       |
| ---------------- | ------------- | -------------- |
| `id`             | SERIAL PK     | ID курса       |
| `title`          | VARCHAR(150)  | Название курса |
| `price`          | DECIMAL(10,2) | Цена           |
| `duration_weeks` | INT           | Длительность   |
| `created_at`     | TIMESTAMP     | Дата создания  |

---

### 📝 **Таблица `enrollments`**

| Поле          | Тип                   | Описание        |
| ------------- | --------------------- | --------------- |
| `id`          | SERIAL PK             | ID записи       |
| `student_id`  | INT FK → students(id) | Студент         |
| `course_id`   | INT FK → courses(id)  | Курс            |
| `enrolled_at` | DATE                  | Дата записи     |
| `is_paid`     | BOOLEAN               | Оплачен ли курс |

---

## 🧱 **Модели (Domain)**

### `Student`

* `Id`
* `FullName`
* `Email`
* `BirthDate`

### `Course`

* `Id`
* `Title`
* `Price`
* `DurationWeeks`

### `Enrollment`

* `Id`
* `StudentId`
* `CourseId`
* `EnrolledAt`
* `IsPaid`

---

## 📜 **Интерфейсы**

### **IStudentService**

```csharp
void AddStudent(Student student);
List<Student> GetAllStudents();
Student GetStudentById(int id);
void UpdateStudent(Student student);
void DeleteStudent(int id);
```

---

### **ICourseService**

```csharp
void AddCourse(Course course);
List<Course> GetAllCourses();
Course GetCourseById(int id);
void UpdateCourse(Course course);
void DeleteCourse(int id);
```

---

### **IEnrollmentService**

```csharp
void EnrollStudent(int studentId, int courseId);
List<Enrollment> GetAllEnrollments();
void DeleteEnrollment(int id);
```

---

## 📊 **Аналитические запросы (ОБЯЗАТЕЛЬНО)**

## 🔹 1. **Самый дорогой курс**

### 📤 **Результат (таблица)**

| id | title | price   | duration_weeks | created_at          |
| -- | ----- | ------- | -------------- | ------------------- |
| 3  | Java  | 1500.00 | 12             | 2024-10-01 10:15:00 |

📌 **Смысл:**
👉 В системе найден **один курс**, у которого максимальная цена.

---

## 🔹 2. **Количество студентов на каждом курсе**

### 📤 **Результат (таблица)**

| title  | count |
| ------ | ----- |
| C#     | 3     |
| Java   | 5     |
| Python | 0     |

📌 **Смысл:**

* C# → 3 студента
* Java → 5 студентов
* Python → **0 студентов** 

---

## 🔹 3. **Средняя цена курсов, на которые записаны студенты**

### 📤 **Результат (таблица)**

| avg     |
| ------- |
| 1200.00 |

📌 **Смысл:**
👉 Средняя цена **только тех курсов**, где **есть записи студентов**.
Курсы без студентов **НЕ учитываются** 

---

## 🔹 4. **Студенты без курсов**

### 📤 **Результат (таблица)**

| id | full_name     | email                                   | birth_date | created_at          |
| -- | ------------- | --------------------------------------- | ---------- | ------------------- |
| 7  | Ali Karimov   | [ali@mail.com](mailto:ali@mail.com)     | 2002-05-14 | 2024-09-20 11:00:00 |
| 9  | Maria Ivanova | [maria@mail.com](mailto:maria@mail.com) | 2001-11-03 | 2024-09-22 14:30:00 |

📌 **Смысл:**
👉 Эти студенты **ни на один курс не записаны**.


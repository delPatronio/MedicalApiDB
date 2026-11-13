
-- 1. GET /api/patients
-- Получение всех пациентов
SELECT *
FROM patients;

-- 2. GET /api/patients/1
-- Получение пациента по ID
SELECT *
FROM patients
WHERE id = 1;

-- 3. POST /api/patients
-- Добавление нового пациента
INSERT INTO patients
(name, gender, birth_date, phone, address, policy_number, has_allergy)
VALUES
('Тестовый пациент', 'М', '2000-05-15',
 '+996555111111', 'Бишкек', 'P-1000', FALSE)
RETURNING id;

-- 4. PUT /api/patients/1
-- Изменение данных пациента
UPDATE patients
SET name = 'Новое имя'
WHERE id = 1;

-- 5. DELETE /api/patients/1
-- Удаление пациента
DELETE FROM patients
WHERE id = 1;

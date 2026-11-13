-- 1. Таблица пациентов
CREATE TABLE patients (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    gender VARCHAR(10) NOT NULL,
    birth_date DATE NOT NULL,
    phone VARCHAR(20) NOT NULL,
    address VARCHAR(250) NOT NULL,
    policy_number VARCHAR(50) NOT NULL UNIQUE,
    has_allergy BOOLEAN NOT NULL DEFAULT FALSE
);

-- 2. Каталог видов справок
CREATE TABLE spravka_types (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    price DECIMAL(10,2) NOT NULL CHECK (price >= 0),
    valid_days INTEGER NOT NULL CHECK (valid_days > 0),
    needs_doctor_exam BOOLEAN NOT NULL DEFAULT FALSE,
    for_children BOOLEAN NOT NULL DEFAULT FALSE
);

-- 3. Выданные справки
CREATE TABLE spravkas (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    patient_id INTEGER NOT NULL,
    spravka_type_id INTEGER NOT NULL,
    name VARCHAR(150) NOT NULL,
    price DECIMAL(10,2) NOT NULL CHECK (price >= 0),
    issued_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    -- Связь с пациентами
    CONSTRAINT fk_spravkas_patients
        FOREIGN KEY (patient_id)
        REFERENCES patients(id),

    -- Связь с каталогом справок
    CONSTRAINT fk_spravkas_types
        FOREIGN KEY (spravka_type_id)
        REFERENCES spravka_types(id)
);


-- Таблица врачей
CREATE TABLE doctors (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    specialization VARCHAR(100) NOT NULL,
    phone VARCHAR(20) NOT NULL
);

-- Таблица записей на приём
CREATE TABLE appointments (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    patient_id INTEGER NOT NULL,
    doctor_id INTEGER NOT NULL,
    appointment_date TIMESTAMP NOT NULL,
    reason VARCHAR(500),
    status VARCHAR(30) NOT NULL DEFAULT 'Scheduled',

    CONSTRAINT fk_appointments_patients
        FOREIGN KEY (patient_id)
        REFERENCES patients(id),

    CONSTRAINT fk_appointments_doctors
        FOREIGN KEY (doctor_id)
        REFERENCES doctors(id),

    CONSTRAINT ck_appointments_status
        CHECK (status IN (
            'Scheduled',
            'Completed',
            'Cancelled'
        ))
);

CREATE INDEX idx_appointments_patient
ON appointments(patient_id);

CREATE INDEX idx_appointments_doctor_date
ON appointments(doctor_id, appointment_date);


-- Индексы для ускорения поиска по внешним ключам
CREATE INDEX idx_spravkas_patient_id
ON spravkas(patient_id);

CREATE INDEX idx_spravkas_type_id
ON spravkas(spravka_type_id);


SELECT
    p.name AS patient_name,
    s.name AS spravka_name,
    s.price,
    s.issued_at
FROM spravkas s
JOIN patients p
    ON s.patient_id = p.id;


SELECT
    p.name AS patient_name,
    st.name AS spravka_type,
    s.price,
    st.valid_days,
    s.issued_at
FROM spravkas s
JOIN patients p
    ON s.patient_id = p.id
JOIN spravka_types st
    ON s.spravka_type_id = st.id;


-- Добавляем пациентов

INSERT INTO patients
(id, name, gender, birth_date, phone, address, policy_number, has_allergy)
OVERRIDING SYSTEM VALUE
VALUES
(1, 'Тынай Качыбеков', 'М', '2000-05-15',
 '+996501400430', 'Бишкек, ул. Ленина 1', 'P-0001', FALSE),

(2, 'Каныкей Кыдыкбекова', 'Ж', '1985-03-02',
 '+996701765432', 'Бишкек, ул. Мира 5', 'P-0002', TRUE),

(3, 'Эмир Умаров', 'М', '2012-09-30',
 '+996701999887', 'Бишкек, ул. Абая 10', 'P-0003', FALSE);


-- Добавляем виды справок
INSERT INTO spravka_types
(id, name, price, valid_days, needs_doctor_exam, for_children)
OVERRIDING SYSTEM VALUE
VALUES
(1, 'Справка 083', 100, 365, TRUE, FALSE),
(2, 'Санитарная книжка', 750, 365, TRUE, FALSE),
(3, 'Справка в бассейн', 300, 30, FALSE, FALSE),
(4, 'Справка в детский лагерь', 400, 60, TRUE, TRUE);


-- Выдаём справки пациентам
INSERT INTO spravkas
(id, patient_id, spravka_type_id, name, price, issued_at)
OVERRIDING SYSTEM VALUE
VALUES
(1, 1, 1, 'Справка 083', 100, '2026-10-01'),
(2, 1, 3, 'Справка в бассейн', 300, '2026-10-15'),
(3, 2, 2, 'Санитарная книжка', 750, '2026-10-20'),
(4, 3, 4, 'Справка в детский лагерь', 400, '2026-10-25'),
(5, 2, 3, 'Справка в бассейн', 300, '2026-11-01');

--Вставляем врачей
INSERT INTO doctors (name, specialization, phone)
VALUES
('Александр Петров', 'Терапевт', '+996555111111'),
('Мария Иванова', 'Педиатр', '+996555222222'),
('Бакыт Осмонов', 'Кардиолог', '+996555333333');


SELECT setval(
    pg_get_serial_sequence('patients', 'id'),
    (SELECT MAX(id) FROM patients)
);

SELECT setval(
    pg_get_serial_sequence('spravka_types', 'id'),
    (SELECT MAX(id) FROM spravka_types)
);

SELECT setval(
    pg_get_serial_sequence('spravkas', 'id'),
    (SELECT MAX(id) FROM spravkas)
);



SELECT
    s.id AS spravka_id,
    p.name AS patient_name,
    st.name AS spravka_type,
    s.price,
    s.issued_at
FROM spravkas s
JOIN patients p ON s.patient_id = p.id
JOIN spravka_types st ON s.spravka_type_id = st.id
ORDER BY s.id;


SELECT COUNT(*) AS spravki_count, SUM(price) AS total FROM spravkas;

--task 1 Регистратура: все пациенты по алфавиту
SELECT *
FROM patients
ORDER BY name ASC;

--task 2 Пациенты, родившиеся в 2000 году и позже
SELECT *
FROM patients
WHERE birth_date >= '2000-01-01'
ORDER BY birth_date;

--task 3 Пациенты без телефона нулл нельзя использовать с дефолт операторами
SELECT *
FROM patients
WHERE phone IS NULL;


--task 4 Поиск пациента по части имени игнорит регистр (ток в постгресе)
SELECT *
FROM patients
WHERE name ILIKE '%ай%';

--task 5 Карточка пациента: все его справки
SELECT
    p.name AS patient_name,
    s.name AS spravka_name,
    s.price,
    s.issued_at
FROM spravkas s
JOIN patients p
    ON s.patient_id = p.id
WHERE p.id = 1;

--task 6 Справки, выписанные в ноябре 2026 года
SELECT *
FROM spravkas
WHERE issued_at >= '2026-11-01'
  AND issued_at < '2026-12-01';


--task 7 Самая дорогая справка в каталоге
SELECT *
FROM spravka_types
ORDER BY price DESC
LIMIT 1;

--task 8 Главврач: количество справок в ноябре и общая сумма
SELECT
    COUNT(*) AS total_spravkas,
    SUM(price) AS total_sum
FROM spravkas
WHERE issued_at >= '2026-11-01'
  AND issued_at < '2026-12-01';

--task 9 Повышение цены одного вида справки
UPDATE spravka_types
SET price = 150
WHERE id = 1;
--проверка
SELECT *
FROM spravka_types
WHERE id = 1;
--ужевыбанныесправки
SELECT *
FROM spravkas
WHERE spravka_type_id = 1;


--task 10 Удаление одной справки
DELETE FROM spravkas
WHERE id = 5;
--проверка
SELECT *
FROM spravkas
ORDER BY id;

--task 11 Бонус: сколько справок у каждого пациента
SELECT
    p.id,
    p.name,
    COUNT(s.id) AS total_spravkas
FROM patients p
LEFT JOIN spravkas s
    ON p.id = s.patient_id
GROUP BY p.id, p.name
ORDER BY p.id;


UPDATE patients
SET name = 'Изменено через pgAdmin'
WHERE policy_number = 'P-0004';


select * from patients

SHOW data_directory;


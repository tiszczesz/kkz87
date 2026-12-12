-- SQLite
CREATE TABLE Students(
  id Integer PRIMARY KEY ,
  firstname VARCHAR(50),
  lastname VARCHAR(50),
  departmentId Integer,
  age Integer
  );
DROP TABLE Students
INSERT INTO Students (firstname, lastname, departmentId, age) VALUES
  ( 'Jan', 'Kowalski', 1, 20),
  ( 'Anna', 'Nowak', 2, 22),
  ( 'Piotr', 'Wiśniewski', 1, 21),
  ( 'Maria', 'Wójcik', 3, 19),
  ( 'Krzysztof', 'Kozłowski', 2, 23),
  ( 'Katarzyna', 'Jankowska', 3, 20),
  ( 'Tomasz', 'Mazur', 1, 24),
  ( 'Magdalena', 'Krawczyk', 2, 21),
  ( 'Paweł', 'Piotrowski', 3, 22),
  ( 'Aleksandra', 'Grabowska', 1, 19);


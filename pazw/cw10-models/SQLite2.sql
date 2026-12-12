-- SQLite
CREATE TABLE Departments (
    id INTEGER  PRIMARY KEY,
    name TEXT NOT NULL,
    description TEXT
);
DROP Table Departments
INSERT INTO Departments ( name, description) VALUES
    ( 'Administracja', 'Obsługa spraw administracyjnych i organizacyjnych'),
    ( 'Finanse', 'Zarządzanie budżetem i finansami'),
    ( 'Marketing', 'Promocja i działania marketingowe'),
    ( 'Sprzedaż', 'Obsługa klientów i sprzedaż produktów'),
    ( 'Kadry', 'Zarządzanie personelem i dokumentacją pracowniczą'),
    ( 'IT', 'Administracja systemami i wsparcie techniczne'),
    ( 'Produkcja', 'Planowanie i realizacja produkcji'),
    ( 'Logistyka', 'Magazynowanie i organizacja dostaw'),
    ( 'Obsługa klienta', 'Pomoc i kontakt z klientami'),
    ( 'Badania i rozwój', 'Prowadzenie badań oraz rozwój nowych produktów');
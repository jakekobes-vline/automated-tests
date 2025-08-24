-- Reset base schema and seed data
DELETE FROM Users;
DELETE FROM Orders;

INSERT INTO Users (Username, PasswordHash, DisplayName)
VALUES ('admin', 'hashedpassword', 'Admin User');

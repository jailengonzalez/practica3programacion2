CREATE DATABASE PROGRAMACION

USE PROGRAMACION;  

GO 

CREATE TABLE Categorias 

( 

CategoriaID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,  

NombreCategoria VARCHAR(50) NOT NULL 

); 

CREATE TABLE Productos 

( 

ProductoID INT PRIMARY KEY NOT NULL IDENTITY(1,1), 

NombreProducto VARCHAR(100) NOT NULL,  

Descripcion VARCHAR(255) NULL, 

Precio DECIMAL(10,2) NOT NULL, 

Stock INT NOT NULL DEFAULT 0, 

CategoriaID INT NULL, 

CONSTRAINT FK_Productos_Categorias 

FOREIGN KEY (CategoriaID) 

REFERENCES Categorias (CategoriaID) 

);

CREATE TABLE Clientes 

  

( 

ClienteID INT IDENTITY(1,1) PRIMARY KEY NOT NULL, 

NombreCompleto VARCHAR(150) NOT NULL,  

CorreoElectronico VARCHAR(100) NULL, 

Telefono VARCHAR(15) NULL, 

Direccion VARCHAR(255) NULL 

);

  

CREATE TABLE Facturas 

( 

FacturaID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,  

ClienteID INT NOT NULL,  

FechaFactura DATETIME NOT NULL,  

Total DECIMAL(10,2) NOT NULL,  

CONSTRAINT FK_Facturas_Clientes 

FOREIGN KEY (ClienteID) 

REFERENCES Clientes(ClienteID) 

); 

  

CREATE TABLE DetallesFacturas  

( 

DetalleID INT IDENTITY(1,1) PRIMARY KEY  NOT NULL, 

FacturaID INT NOT NULL, 

ProductoID INT NOT NULL,  

Cantidad INT NOT NULL,  

Precio DECIMAL(10,2) NOT NULL,  

Impuesto DECIMAL(10,2) NOT NULL,  

Subtotal DECIMAL(10,2) NOT NULL,  

CONSTRAINT FK_DetalleFactura_Facturas 

FOREIGN KEY (FacturaID) 

REFERENCES Facturas(FacturaID), 

CONSTRAINT FK_DetalleFactura_Productos 

FOREIGN KEY (ProductoID) 

REFERENCES Productos(ProductoID) 

); 

  

CREATE TABLE Proveedores 

( 

ProveedorID INT IDENTITY(1,1) PRIMARY KEY NOT NULL, 

NombreProveedor VARCHAR(100) NOT NULL, 

Telefono VARCHAR(15) NULL, 

CorreoElectronico VARCHAR(100) NULL 

); 

  

CREATE TABLE COMPRAS  

( 

CompraID INT IDENTITY(1,1) PRIMARY KEY NOT NULL, 

ProveedorID INT NOT NULL,  

FechaCompra DATETIME NOT NULL, 

Total DECIMAL(10,2) NOT NULL 

CONSTRAINT FK_Compras_Proveedores 

FOREIGN KEY (ProveedorID) 

REFERENCES Proveedores(ProveedorID) 

); 

  

CREATE TABLE DetallesCompras  

( 

DetalleCompraID INT IDENTITY(1,1) PRIMARY KEY NOT NULL, 

CompraID INT NOT NULL,  

ProductoID INT NOT NULL, 

Cantidad INT NOT NULL,  

CostoUnitario DECIMAL(10,2) NOT NULL,  

Impuesto DECIMAL(10,2) NOT NULL,  

Subtotal DECIMAL(10,2)NOT NULL, 

CONSTRAINT FK_DetalleCompra_Compras 

FOREIGN KEY (CompraID) 

REFERENCES Compras(CompraID), 

CONSTRAINT FK_DetalleCompra_Productos 

FOREIGN KEY (ProductoID) 

REFERENCES Productos(ProductoID) 

); 

INSERT INTO Categorias (NombreCategoria) VALUES 

('Lácteos'), 

('Carnes'), 

('Panadería'), 

('Aseo Personal');

Select * from Categorias;

INSERT INTO Productos (NombreProducto, Descripcion, Precio, Stock, CategoriaID) VALUES 

('Leche entera', 'Leche entera 1 litro', 75.00, 40, 1), 

('Queso blanco', 'Queso blanco por libra', 180.00, 25, 1), 

('Yogurt natural', 'Yogurt natural 500 ml', 65.00, 30, 1); 
INSERT INTO Productos (NombreProducto, Descripcion, Precio, Stock, CategoriaID) VALUES 

('Pollo fresco', 'Pollo entero por libra', 95.00, 50, 2), 

('Carne de res', 'Carne de res por libra', 220.00, 20, 2), 

('Chuleta de cerdo', 'Chuleta por libra', 160.00, 30, 2); 

  

INSERT INTO Productos (NombreProducto, Descripcion, Precio, Stock, CategoriaID) VALUES 

('Pan sobao', 'Pan sobao grande', 60.00, 35, 3), 

('Bizcocho pequeño', 'Bizcocho personal', 120.00, 15, 3); 

INSERT INTO Productos (NombreProducto, Descripcion, Precio, Stock, CategoriaID) VALUES 

('Shampoo', 'Shampoo 400 ml', 250.00, 20, 4), 

('Pasta dental', 'Pasta dental 150 g', 110.00, 45, 4); 

 

 Select * from Productos;

 INSERT INTO Clientes (NombreCompleto, CorreoElectronico, Telefono, Direccion) VALUES 

('Cesarina Gomez', 'cesagomez04@gmail.com', '8094443233', 'Neyba'), 

('Jameisi Gonzalez', 'jgonza90@gmail.com', '8096191090', 'Neyba'), 

('María Diaz', 'diazmaria73@gmail.com', '8093148025', 'Los Rios'), 

('Jose Perez', NULL, '8497859621', 'Villa Jaragua'), 

('Manola Cuevas ', 'ManoCuevas1258@gmail.com', NULL, 'Cerro al Medio'), 

('Carlos Vasquez', 'carlosv33@gmail.com', '8298526415', 'Neyba'); 

Select * from Clientes;

INSERT INTO Facturas (ClienteID, FechaFactura, Total) VALUES 

(1, GETDATE(), 2500.00), 

(2, GETDATE(), 1700.00), 

(3, GETDATE(), 800.00), 

(4, GETDATE(), 1950.00), 

(5, GETDATE(), 4300.00), 

(6, GETDATE(), 1900.00); 

Select * from Facturas;

  

INSERT INTO DetallesFacturas (FacturaID, ProductoID, Cantidad, Precio, Impuesto, Subtotal) VALUES 

(1, 1, 2, 75.00, 27.00, 177.00), 

(1, 4, 1, 95.00, 17.10, 112.10), 

(1, 7, 2, 60.00, 21.60, 141.60), 

(1, 9, 1, 250.00, 45.00, 295.00); 

  

INSERT INTO DetallesFacturas (FacturaID, ProductoID, Cantidad, Precio, Impuesto, Subtotal) VALUES 

(2, 2, 1, 180.00, 32.40, 212.40), 

(2, 5, 1, 220.00, 39.60, 259.60), 

(2, 8, 2, 120.00, 43.20, 283.20), 

(2, 10, 1, 110.00, 19.80, 129.80); 

  

INSERT INTO DetallesFacturas (FacturaID, ProductoID, Cantidad, Precio, Impuesto, Subtotal) VALUES 

(3, 3, 1, 65.00, 11.70, 76.70), 

(3, 7, 1, 60.00, 10.80, 70.80), 

(3, 1, 1, 75.00, 13.50, 88.50), 

(3, 6, 1, 160.00, 28.80, 188.80); 

  

INSERT INTO DetallesFacturas (FacturaID, ProductoID, Cantidad, Precio, Impuesto, Subtotal) VALUES 

(4, 4, 2, 95.00, 34.20, 224.20), 

(4, 2, 1, 180.00, 32.40, 212.40), 

(4, 8, 1, 120.00, 21.60, 141.60), 

(4, 10, 1, 110.00, 19.80, 129.80); 

  

INSERT INTO DetallesFacturas (FacturaID, ProductoID, Cantidad, Precio, Impuesto, Subtotal) VALUES 

(5, 5, 2, 220.00, 79.20, 519.20), 

(5, 9, 1, 250.00, 45.00, 295.00), 

(5, 3, 2, 65.00, 23.40, 153.40), 

(5, 7, 3, 60.00, 32.40, 212.40); 

  

INSERT INTO DetallesFacturas (FacturaID, ProductoID, Cantidad, Precio, Impuesto, Subtotal) VALUES 

(6, 6, 2, 160.00, 57.60, 377.60), 

(6, 1, 1, 75.00, 13.50, 88.50), 

(6, 4, 1, 95.00, 17.10, 112.10), 

(6, 10, 1, 110.00, 19.80, 129.80); 

Select * from DetallesFacturas;

  

INSERT INTO Proveedores (NombreProveedor, Telefono, CorreoElectronico) VALUES 

('Distribuidora El Sur', '8092417561', 'elsur@gmail.com'), 

('Carnes Magras', '8092234562', 'carnesmagras@hotmail.com'), 

('Lácteos Naturales', '8096329874', 'lacteosnaturales@gmail.com'), 

('Panadería Rich', '8098523691', 'richpanaderia@gmail.com'), 

('Todo Dar SRL', '8095279733', 'tododarsuplidores@gmail.com'); 

Select * from Proveedores;

INSERT INTO Compras (ProveedorID, FechaCompra, Total) VALUES 

(1, GETDATE(), 4500.00), 

(2, GETDATE(), 3200.50), 

(3, GETDATE(), 5100.75), 

(4, GETDATE(), 2800.00), 

(5, GETDATE(), 3900.25); 

Select * from Proveedores;

INSERT INTO DetallesCompras (CompraID, ProductoID, Cantidad, CostoUnitario, Impuesto, Subtotal) VALUES 

(1, 1, 10, 60.00, 72.00, 672.00), 

(1, 2, 5, 150.00, 90.00, 840.00), 

(1, 3, 8, 55.00, 66.00, 506.00), 

(1, 4, 6, 90.00, 64.80, 604.80); 

  

INSERT INTO DetallesCompras (CompraID, ProductoID, Cantidad, CostoUnitario, Impuesto, Subtotal) VALUES 

(2, 5, 7, 200.00, 98.00, 1498.00), 

(2, 6, 4, 140.00, 67.20, 627.20), 

(2, 7, 12, 45.00, 64.80, 604.80), 

(2, 8, 3, 100.00, 54.00, 354.00); 

  

INSERT INTO DetallesCompras (CompraID, ProductoID, Cantidad, CostoUnitario, Impuesto, Subtotal) VALUES 

(3, 9, 6, 210.00, 113.40, 1373.40), 

(3, 10, 10, 90.00, 162.00, 1062.00), 

(3, 1, 15, 60.00, 162.00, 1062.00), 

(3, 2, 8, 150.00, 216.00, 1416.00); 

  

INSERT INTO DetallesCompras (CompraID, ProductoID, Cantidad, CostoUnitario, Impuesto, Subtotal) VALUES 

(4, 3, 10, 55.00, 99.00, 649.00), 

(4, 4, 7, 90.00, 113.40, 743.40), 

(4, 5, 5, 200.00, 180.00, 1180.00), 

(4, 6, 6, 140.00, 151.20, 991.20); 

  

INSERT INTO DetallesCompras (CompraID, ProductoID, Cantidad, CostoUnitario, Impuesto, Subtotal) VALUES 

(5, 7, 20, 45.00, 162.00, 1062.00), 

(5, 8, 8, 100.00, 144.00, 944.00), 

(5, 9, 4, 210.00, 151.20, 991.20), 

(5, 10, 6, 90.00, 97.20, 637.20);

Select * from DetallesCompras;
  
  SELECT * 

FROM Productos 

WHERE Stock <= 5; 

SELECT 
    ProductoID,
    NombreProducto,
    Precio,
    Stock
FROM Productos
WHERE CategoriaID = 1;

SELECT 
    SUM(Subtotal) AS TotalFactura
FROM DetallesFacturas
WHERE FacturaID = 1;
 

UPDATE Productos
SET Precio = Precio * 1.10
WHERE CategoriaID = 2;

SELECT NombreProducto, Precio
FROM Productos
WHERE CategoriaID = 2;

UPDATE Clientes
SET Direccion = 'Barahona'
WHERE ClienteID = 1;

UPDATE Productos
SET Precio = 410.00
WHERE ProductoID = 3;

SELECT NombreProducto, Precio
FROM Productos
WHERE ProductoID = 3;

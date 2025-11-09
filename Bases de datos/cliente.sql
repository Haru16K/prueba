CREATE OR ALTER PROCEDURE spInsertarCliente
    @dni NVARCHAR(20),
    @nombre NVARCHAR(100),
    @direccion NVARCHAR(200),
    @telefono NVARCHAR(20),
    @fecha DATETIME,
    @estCliente BIT
AS
BEGIN
    INSERT INTO Cliente (dni, nombre, direccion, telefono, fecha, estCliente)
    VALUES (@dni, @nombre, @direccion, @telefono, @fecha, @estCliente)
END

CREATE or alter PROCEDURE spEditarCliente
    @idCliente INT,
    @dni VARCHAR(20),
    @nombre VARCHAR(100),
    @direccion VARCHAR(150),
    @telefono VARCHAR(20),
    @fecha DATETIME,
    @estCliente BIT
AS
BEGIN
    UPDATE Cliente
    SET dni = @dni,
        nombre = @nombre,
        direccion = @direccion,
        telefono = @telefono,
        fecha = @fecha,
        estCliente = @estCliente
    WHERE idCliente = @idCliente
END

CREATE or alter PROCEDURE spDeshabilitarCliente
    @idCliente INT,
    @estCliente BIT
AS
BEGIN
    UPDATE Cliente
    SET estCliente = @estCliente
    WHERE idCliente = @idCliente
END

CREATE PROCEDURE spBuscarCliente
    @texto NVARCHAR(100)
AS
BEGIN
    SELECT idCliente, dni, nombre, direccion, telefono, fecha, estCliente
    FROM Cliente
    WHERE dni LIKE '%' + @texto + '%'
       OR nombre LIKE '%' + @texto + '%'
END

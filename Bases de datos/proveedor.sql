CREATE TABLE Proveedores
(
    IdProveedor INT IDENTITY(1,1) PRIMARY KEY,
    RazonSocial NVARCHAR(200) NOT NULL,
    RUC NVARCHAR(20) NOT NULL,
    Direccion NVARCHAR(250),
    Telefono NVARCHAR(20),
    Ciudad NVARCHAR(100),
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    Estado BIT NOT NULL DEFAULT 1
);

CREATE PROCEDURE spListarProveedores
AS
BEGIN
    SELECT IdProveedor, RazonSocial, RUC, Direccion, Telefono, Ciudad, FechaRegistro, Estado
    FROM Proveedores
    ORDER BY RazonSocial;
END

CREATE PROCEDURE spInsertarProveedor
    @RazonSocial NVARCHAR(200),
    @RUC NVARCHAR(20),
    @Direccion NVARCHAR(250),
    @Telefono NVARCHAR(20),
    @Ciudad NVARCHAR(100),
    @FechaRegistro DATETIME,
    @Estado BIT
AS
BEGIN
    INSERT INTO Proveedores (RazonSocial, RUC, Direccion, Telefono, Ciudad, FechaRegistro, Estado)
    VALUES (@RazonSocial, @RUC, @Direccion, @Telefono, @Ciudad, @FechaRegistro, @Estado);
END

CREATE PROCEDURE spEditarProveedor
    @IdProveedor INT,
    @RazonSocial NVARCHAR(200),
    @RUC NVARCHAR(20),
    @Direccion NVARCHAR(250),
    @Telefono NVARCHAR(20),
    @Ciudad NVARCHAR(100),
    @FechaRegistro DATETIME,
    @Estado BIT
AS
BEGIN
    UPDATE Proveedores
    SET RazonSocial = @RazonSocial,
        RUC = @RUC,
        Direccion = @Direccion,
        Telefono = @Telefono,
        Ciudad = @Ciudad,
        FechaRegistro = @FechaRegistro,
        Estado = @Estado
    WHERE IdProveedor = @IdProveedor;
END

CREATE PROCEDURE spDeshabilitarProveedor
    @IdProveedor INT,
    @Estado BIT
AS
BEGIN
    UPDATE Proveedores
    SET Estado = @Estado
    WHERE IdProveedor = @IdProveedor;
END

CREATE PROCEDURE spBuscarProveedor
    @texto NVARCHAR(100)
AS
BEGIN
    SELECT IdProveedor, RazonSocial, RUC, Direccion, Telefono, Ciudad, FechaRegistro, Estado
    FROM Proveedores
    WHERE RUC LIKE '%' + @texto + '%'
       OR RazonSocial LIKE '%' + @texto + '%'
    ORDER BY RazonSocial;
END

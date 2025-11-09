CREATE TABLE Producto (
    id_producto INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    categoria VARCHAR(20) CHECK (categoria IN ('Medicamento', 'Producto')),
    descripcion VARCHAR(200),
    principio_activo VARCHAR(100) NULL,
    concentracion VARCHAR(50) NULL,
    forma_farmaceutica VARCHAR(50) NULL,
    registro_sanitario VARCHAR(50) NULL,
    fecha_vencimiento DATE NULL,
    lote VARCHAR(50) NULL,
    proveedor VARCHAR(100),
    precio_compra DECIMAL(10,2) NOT NULL,
    precio_venta DECIMAL(10,2) NOT NULL,
    stock INT NOT NULL DEFAULT 0,
    ubicacion VARCHAR(50),
    estado VARCHAR(20) DEFAULT 'Activo',
    fecha_registro DATETIME DEFAULT GETDATE()
);

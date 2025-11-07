USE UsuariosDB;
GO

CREATE TABLE tbUsuario (
    idUsuario INT IDENTITY(1,1) PRIMARY KEY,
    nombreUsuario VARCHAR(50) NOT NULL UNIQUE,
    correo VARCHAR(100) NOT NULL UNIQUE,
    contrasena VARCHAR(200) NOT NULL,
    rol VARCHAR(20) NOT NULL,
    estado BIT NOT NULL
);

CREATE TABLE tbPreguntaSeguridad (
    idPregunta INT IDENTITY(1,1) PRIMARY KEY,
    idUsuario INT NOT NULL FOREIGN KEY REFERENCES tbUsuario(idUsuario),
    pregunta1 VARCHAR(200),
    respuesta1 VARCHAR(200),
    pregunta2 VARCHAR(200),
    respuesta2 VARCHAR(200)
);

CREATE TABLE tbFormulario (
    idFormulario INT IDENTITY(1,1) PRIMARY KEY,
    nombreFormulario VARCHAR(100),
    descripcion VARCHAR(200)
);

INSERT INTO tbFormulario (nombreFormulario, descripcion) VALUES
('Usuarios', 'Gestión de usuarios'),
('Inventario', 'Gestión de productos e inventario'),
('Ventas', 'Registro de compras y ventas'),
('Reportes', 'Visualización de estadísticas y reportes'),
('Seguridad', 'Gestión de preguntas y cambio de clave'),
('Configuración', 'Opciones del sistema y roles');

CREATE TABLE tbPermisoFormulario (
    idPermiso INT IDENTITY(1,1) PRIMARY KEY,
    idUsuario INT NOT NULL FOREIGN KEY REFERENCES tbUsuario(idUsuario),
    idFormulario INT NOT NULL FOREIGN KEY REFERENCES tbFormulario(idFormulario),
    lectura BIT,
    escritura BIT,
    eliminacion BIT
);

CREATE TABLE tbAccesoFormulario (
    idAcceso INT IDENTITY(1,1) PRIMARY KEY,
    idUsuario INT NOT NULL FOREIGN KEY REFERENCES tbUsuario(idUsuario),
    idFormulario INT NOT NULL FOREIGN KEY REFERENCES tbFormulario(idFormulario)
);

CREATE TABLE tbProducto (
    idProducto INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(100) NOT NULL,
    cantidad INT NOT NULL,
    precio DECIMAL(10,2) NOT NULL,
    estado BIT NOT NULL 
);

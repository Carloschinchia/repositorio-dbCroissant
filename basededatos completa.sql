create database dbCroissant;

use dbCroissant;

-- 1 tabla PAIS
CREATE TABLE Pais (
    Pais_id INT identity(1,1) primary key,
    Nombre_pais VARCHAR(100) NOT NULL
);

-- 2 tabla CIUDAD
CREATE TABLE Ciudad (
    Ciudad_id int identity(1,1) primary key,
    Pais_id INT NOT NULL,
    Nombre_ciudad VARCHAR(100) NOT NULL,
    FOREIGN KEY (Pais_id) REFERENCES Pais(Pais_id)
);

-- 3 tabla DIRECCION
CREATE TABLE Direccion (
    Direccion_id int identity(1,1) primary key,
    Ciudad_id INT NOT NULL,
    Direccion  VARCHAR(255) NOT NULL,
    Codigo_postal VARCHAR(20) not null,
    FOREIGN KEY (Ciudad_id) REFERENCES Ciudad(Ciudad_id)
);

-- 4. USUARIO
CREATE TABLE Usuario (
    Usuario_id int identity(1,1) primary key,
    Correo          VARCHAR(150) UNIQUE NOT NULL,
    Contrasena      VARCHAR(255) NOT NULL,   
    Nombre          VARCHAR(100) NOT NULL,
    Apellido        VARCHAR(100) NOT NULL,
    Numero          VARCHAR(20) not null,
    Imagen_perfil   VARCHAR(255),
    Suscripcion     bit,
);


-- 5 tabla DIRECCION_USUARIO 
CREATE TABLE Direccion_Usuario (
    Direccion_usuario_id int identity(1,1) primary key,
    Direccion_id           INT NOT NULL,
    Usuario_id              INT NOT NULL,
    Tipo_entrega            VARCHAR(50),     
    Preferida               Bit not null,
    FOREIGN KEY (Direccion_id) REFERENCES Direccion(Direccion_id),
    FOREIGN KEY (Usuario_id) REFERENCES Usuario(Usuario_id)
);

-- 6. PREGUNTAS
CREATE TABLE Preguntas (
    PreguntaID  int identity(1,1) primary key,
    Pregunta    VARCHAR(255) NOT NULL
);

-- 7.Usuario_Pregunta
CREATE TABLE Usuario_Pregunta (
    Usuario_Pregunta_id int identity(1,1) primary key,
    Usuario_id      INT NOT NULL,
    PreguntaID      INT NOT NULL,
    Respuesta       VARCHAR(255) NOT NULL,  
    FOREIGN KEY (Usuario_id) REFERENCES Usuario(Usuario_id),
    FOREIGN KEY (PreguntaID) REFERENCES Preguntas(PreguntaID)
);
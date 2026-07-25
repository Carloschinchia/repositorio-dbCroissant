use dbCroissant;


-- 1. Insertar País
INSERT INTO Pais (Nombre_pais) 
VALUES ('Colombia');

-- 2. Insertar Ciudad (Usando el ID del país insertado)
INSERT INTO Ciudad (Pais_id, Nombre_ciudad) 
VALUES (1, 'Valledupar');

-- 3. Insertar Direcciones (Usando el ID de la ciudad insertada)
INSERT INTO Direccion (Ciudad_id, Direccion, Codigo_postal)
VALUES 
(1, 'calle 5 2-39', '69002'),
(1, 'calle 4 12-42', '85643');

-- 4. Insertar Usuario 
-- (Se cambió 'Contraseña' por 'Contrasena' para que coincida con tu tabla)
INSERT INTO Usuario (Correo, Contrasena, Nombre, Apellido, Numero, Imagen_perfil, Suscripcion)
VALUES ('chinchiacarlos7@gmail.com', '12345', 'Carlos', 'Chinchia', '3127793850', '', 1);

-- 5. Insertar Preguntas
-- (Mantenemos la estructura limpia)
INSERT INTO Preguntas (Pregunta) 
VALUES
('¿Cuál es el apellido de soltera de su madre?'),
('¿Cuál fue tu primer colegio?'),
('¿Cuál es el nombre de su mascota?');

-- 6. Insertar Respuesta del Usuario
-- (Se corrigió el nombre de la tabla a 'Usuario_Pregunta' en singular y la columna a 'PreguntaID')
INSERT INTO Usuario_Pregunta (Usuario_id, PreguntaID, Respuesta)
VALUES (1, 1, 'Arciniegas');
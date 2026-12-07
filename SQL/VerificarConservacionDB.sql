USE [ConservacionDB];
GO

-- Verificá que estás en la instancia local que usa la API.
SELECT @@SERVERNAME AS servidor, DB_NAME() AS base_de_datos;

SELECT t.name AS tabla, c.column_id, c.name AS columna, ty.name AS tipo,
       c.max_length AS bytes_maximos, c.precision, c.scale,
       c.is_nullable AS permite_null, c.is_identity AS autoincremental
FROM sys.tables AS t
JOIN sys.columns AS c ON c.object_id = t.object_id
JOIN sys.types AS ty ON ty.user_type_id = c.user_type_id
WHERE t.name IN ('Area_Conservacion', 'Especie', 'Registro_Especie', 'Personal',
                 'Actividad_Conservacion', 'Monitoreo_Ambiental', 'Amenaza', 'Usuario')
ORDER BY t.name, c.column_id;

SELECT OBJECT_NAME(k.parent_object_id) AS tabla, k.name AS restriccion, k.type_desc, c.name AS columna
FROM sys.key_constraints AS k
JOIN sys.index_columns AS i ON i.object_id = k.parent_object_id AND i.index_id = k.unique_index_id
JOIN sys.columns AS c ON c.object_id = i.object_id AND c.column_id = i.column_id
WHERE i.key_ordinal > 0
ORDER BY tabla, restriccion, i.key_ordinal;

SELECT f.name AS relacion, OBJECT_NAME(f.parent_object_id) AS tabla,
       COL_NAME(fc.parent_object_id, fc.parent_column_id) AS columna,
       OBJECT_NAME(f.referenced_object_id) AS tabla_referenciada,
       COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS columna_referenciada,
       f.is_disabled AS deshabilitada, f.is_not_trusted AS sin_verificar
FROM sys.foreign_keys AS f
JOIN sys.foreign_key_columns AS fc ON fc.constraint_object_id = f.object_id;

SELECT OBJECT_NAME(parent_object_id) AS tabla, name AS restriccion, definition
FROM sys.check_constraints;

DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;

SELECT 'Area_Conservacion' AS tabla, COUNT(*) AS filas FROM dbo.Area_Conservacion
UNION ALL SELECT 'Especie', COUNT(*) FROM dbo.Especie
UNION ALL SELECT 'Personal', COUNT(*) FROM dbo.Personal
UNION ALL SELECT 'Registro_Especie', COUNT(*) FROM dbo.Registro_Especie
UNION ALL SELECT 'Actividad_Conservacion', COUNT(*) FROM dbo.Actividad_Conservacion
UNION ALL SELECT 'Monitoreo_Ambiental', COUNT(*) FROM dbo.Monitoreo_Ambiental
UNION ALL SELECT 'Amenaza', COUNT(*) FROM dbo.Amenaza
UNION ALL SELECT 'Usuario', COUNT(*) FROM dbo.Usuario;

SELECT nombre_usuario, rol, activo,
       CASE WHEN contrasena_hash LIKE 'PBKDF2$%' THEN 'PBKDF2'
            WHEN LEN(contrasena_hash) = 64 AND contrasena_hash NOT LIKE '%[^0-9A-Fa-f]%' THEN 'SHA-256 heredado'
            ELSE 'Formato por revisar' END AS formato_contrasena
FROM dbo.Usuario
ORDER BY rol, nombre_usuario;

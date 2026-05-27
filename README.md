# Sistema de Evaluación Digital INEA

Este repositorio contiene la plataforma digital de evaluación construida con ASP.NET Web Forms, PostgreSQL (Supabase) y Bootstrap 5.

## 1. Configuración de Base de Datos (Supabase)

Abre el panel de SQL Editor en tu proyecto de Supabase y ejecuta el siguiente script para crear el esquema relacional y poblar los datos de prueba obligatorios:

```sql
-- 1. Niveles Educativos
CREATE TABLE NivelesEducativos (
    IdNivel SERIAL PRIMARY KEY,
    NombreNivel VARCHAR(100) NOT NULL
);

-- 2. Materias
CREATE TABLE Materias (
    IdMateria SERIAL PRIMARY KEY,
    NombreMateria VARCHAR(150) NOT NULL,
    IdNivel INTEGER REFERENCES NivelesEducativos(IdNivel) ON DELETE CASCADE
);

-- 3. Alumnos
CREATE TABLE Alumnos (
    IdAlumno SERIAL PRIMARY KEY,
    NombreCompleto VARCHAR(200) NOT NULL,
    CURP CHAR(18) UNIQUE NOT NULL,
    FechaRegistro DATE DEFAULT CURRENT_DATE,
    IdNivel INTEGER REFERENCES NivelesEducativos(IdNivel)
);

-- 4. Usuarios (Personal Administrativo/Asesores)
CREATE TABLE Usuarios (
    IdUsuario SERIAL PRIMARY KEY,
    NombreUsuario VARCHAR(50) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Rol VARCHAR(20) NOT NULL CHECK (Rol IN ('Admin', 'Asesor'))
);

-- 5. Exámenes
CREATE TABLE Examenes (
    IdExamen SERIAL PRIMARY KEY,
    Titulo VARCHAR(200) NOT NULL,
    FechaCreacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    Activo BOOLEAN DEFAULT TRUE,
    IdMateria INTEGER REFERENCES Materias(IdMateria) ON DELETE CASCADE
);

-- 6. Preguntas
CREATE TABLE Preguntas (
    IdPregunta SERIAL PRIMARY KEY,
    TextoPregunta TEXT NOT NULL,
    Puntaje INTEGER DEFAULT 1,
    IdExamen INTEGER REFERENCES Examenes(IdExamen) ON DELETE CASCADE
);

-- 7. Opciones de Respuesta
CREATE TABLE OpcionesRespuestas (
    IdOpcion SERIAL PRIMARY KEY,
    TextoOpcion TEXT NOT NULL,
    EsCorrecta BOOLEAN NOT NULL DEFAULT FALSE,
    IdPregunta INTEGER REFERENCES Preguntas(IdPregunta) ON DELETE CASCADE
);

-- 8. Calificaciones (Resultados de evaluaciones)
CREATE TABLE Calificaciones (
    IdCalificacion SERIAL PRIMARY KEY,
    Calificacion DECIMAL(5,2) NOT NULL,
    FechaAplicacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    IdAlumno INTEGER REFERENCES Alumnos(IdAlumno) ON DELETE CASCADE,
    IdExamen INTEGER REFERENCES Examenes(IdExamen) ON DELETE CASCADE,
    RespuestasDetalle TEXT
);

-- 9. Asesores y sus Materias Asignadas (Relación N:M)
CREATE TABLE AsesoresMaterias (
    IdUsuario INTEGER REFERENCES Usuarios(IdUsuario) ON DELETE CASCADE,
    IdMateria INTEGER REFERENCES Materias(IdMateria) ON DELETE CASCADE,
    PRIMARY KEY (IdUsuario, IdMateria)
);

-- 10. Exámenes Asignados a Alumnos
CREATE TABLE ExamenesAsignados (
    IdAsignacion SERIAL PRIMARY KEY,
    IdAlumno INTEGER REFERENCES Alumnos(IdAlumno) ON DELETE CASCADE,
    IdExamen INTEGER REFERENCES Examenes(IdExamen) ON DELETE CASCADE,
    FechaAsignacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    Realizado BOOLEAN DEFAULT FALSE
);

-- ==========================================
-- DATOS DE PRUEBA OBLIGATORIOS (INSERTS)
-- ==========================================

-- Niveles
INSERT INTO NivelesEducativos (NombreNivel) VALUES ('Inicial'), ('Primaria'), ('Secundaria');

-- Usuario Admin (contraseña: admin123 en SHA256)
-- Hash de 'admin123' es 240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9
INSERT INTO Usuarios (NombreUsuario, PasswordHash, Rol) 
VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin');

-- Alumno de prueba
INSERT INTO Alumnos (NombreCompleto, CURP, IdNivel) 
VALUES ('Juan Pérez', 'TESTCURP1234567890', 2);

-- Materia y Examen de prueba
INSERT INTO Materias (NombreMateria, IdNivel) VALUES ('Matemáticas Básicas', 2);
INSERT INTO Examenes (Titulo, IdMateria) VALUES ('Examen Diagnóstico de Matemáticas', 1);

-- Preguntas y Opciones
INSERT INTO Preguntas (TextoPregunta, IdExamen) VALUES ('¿Cuánto es 5 + 7?', 1);
INSERT INTO OpcionesRespuestas (TextoOpcion, EsCorrecta, IdPregunta) VALUES ('10', FALSE, 1), ('12', TRUE, 1), ('15', FALSE, 1);

INSERT INTO Preguntas (TextoPregunta, IdExamen) VALUES ('¿Cuál es la capital de México?', 1);
INSERT INTO OpcionesRespuestas (TextoOpcion, EsCorrecta, IdPregunta) VALUES ('Guadalajara', FALSE, 2), ('Monterrey', FALSE, 2), ('CDMX', TRUE, 2);

INSERT INTO Preguntas (TextoPregunta, IdExamen) VALUES ('¿Cuántos estados tiene la República Mexicana?', 1);
INSERT INTO OpcionesRespuestas (TextoOpcion, EsCorrecta, IdPregunta) VALUES ('31', FALSE, 3), ('32', TRUE, 3), ('50', FALSE, 3);

-- Asignar el examen al alumno de prueba
INSERT INTO ExamenesAsignados (IdAlumno, IdExamen) VALUES (1, 1);
```

### 1.1 Configurar Cadena de Conexión
1. En tu panel de Supabase, ve a **Settings > Database**.
2. Copia el Connection String y modifica `Host`, `Port`, `Database`, `Username` y `Password`.
3. Pega esta cadena en el archivo `SistemaEvaluacionINEA/Web.config` dentro del nodo `<connectionStrings>`.

---

## 2. Instrucciones para GitHub y PAT (Personal Access Token)

Para que el script `automate_git.ps1` pueda subir código sin solicitar contraseña iterativamente:
1. Entra a tu cuenta de GitHub > **Settings > Developer Settings > Personal access tokens (Tokens (classic))**.
2. Genera un nuevo token marcando el alcance `repo`.
3. Copia el token generado.
4. Cuando Windows te solicite credenciales al ejecutar el push por primera vez (o en el Git Credential Manager), utiliza tu nombre de usuario y pega este **Token** como contraseña.
5. Edita el archivo `automate_git.ps1` y asegúrate de reemplazar el string `$repoUrl` con la URL de tu repositorio.

---

## 3. Credenciales de Prueba del Sistema

**Panel Administrativo (`Login.aspx`):**
- **Usuario:** `admin`
- **Contraseña:** `admin123`

**Portal del Alumno (`LoginAlumno.aspx`):**
- **CURP:** `TESTCURP1234567890`

---

## 4. Estructura y Capas
- `/Repositories`: Capa de Acceso a Datos mediante **ADO.NET** (Npgsql). Protección contra inyección SQL asegurada.
- `/Models`: Entidades (POCOs).
- `/Services`: Integraciones (PDF con iText, y Validación Externa con HTTPClient).
- `/api/Preguntas.ashx`: Endpoints para el sistema de exámenes AJAX de lado del cliente.
- `Alumnos.aspx` / `Examenes.aspx`: Vistas responsivas, tablas dinámicas colapsables para móviles e integración con Bootstrap 5 Modals.

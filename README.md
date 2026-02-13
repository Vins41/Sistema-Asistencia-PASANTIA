# 📋 Sistema de Control de Asistencia - Shuan EIRL

Sistema de escritorio desarrollado durante mi pasantía en **Consultoría y Gestión Inmobiliaria Shuan EIRL**. El proyecto automatiza el control de jornada laboral, permitiendo una gestión digitalizada y segura de los registros de personal.

## 🚀 Funcionalidades Principales
* **Gestión de Empleados:** Registro, edición y mantenimiento de datos del personal.
* **Control de Marcaciones:** Registro automatizado de horas de entrada y salida con validación de DNI.
* **Integridad de Datos:** Uso de llaves foráneas y restricciones a nivel de base de datos para evitar registros huérfanos.

## 🛠️ Stack Tecnológico
* **Lenguaje:** C# (.NET Core)
* **Arquitectura:** Modelo-Vista-Controlador (MVC)
* **ORM:** Entity Framework Core
* **Base de Datos:** SQL Server
* **Herramientas:** Visual Studio, Git/GitHub

## 🏗️ Arquitectura de Datos
El sistema utiliza una base de datos relacional normalizada para garantizar la trazabilidad de la asistencia.



### Script de la Base de Datos (SQL)
Para replicar el entorno, ejecuta el siguiente script en SQL Server:

```sql
CREATE DATABASE ASISTENCIA;
GO
USE ASISTENCIA;
GO

-- 1. Tabla de Empleados
CREATE TABLE empleados (
    dni CHAR(8) PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    otros_datos VARCHAR(255) NULL
);
GO

-- 2. Tabla de Registro de Entradas
CREATE TABLE registro_entradas (
    id INT IDENTITY(1,1) PRIMARY KEY,
    dni_empleado CHAR(8) NOT NULL,
    fecha DATE DEFAULT CAST(GETDATE() AS DATE),
    hora_entrada TIME DEFAULT CONVERT(TIME, GETDATE()),
    CONSTRAINT FK_Entrada_Empleado FOREIGN KEY (dni_empleado) REFERENCES empleados(dni)
);
GO

-- 3. Tabla de Registro de Salidas
CREATE TABLE registro_salidas (
    id INT IDENTITY(1,1) PRIMARY KEY,
    dni_empleado CHAR(8) NOT NULL,
    fecha DATE DEFAULT CAST(GETDATE() AS DATE),
    hora_salida TIME DEFAULT CONVERT(TIME, GETDATE()),
    CONSTRAINT FK_Salida_Empleado FOREIGN KEY (dni_empleado) REFERENCES empleados(dni)
);
GO

-- Datos de prueba
INSERT INTO empleados (dni, nombre, apellido, otros_datos)
VALUES 
    ('12345678', 'Juan', 'Pérez', 'Sistemas - Shuan EIRL'),
    ('87654321', 'Ana', 'Gómez', 'Administración');

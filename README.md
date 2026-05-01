# 🏋️ Gestión Gimnasios

Aplicación de escritorio para la gestión integral de gimnasios. Desarrollada en C# con Windows Forms.

![Estado](https://img.shields.io/badge/Estado-Obsoleto%20%2F%20Archivado-red)
![Plataforma](https://img.shields.io/badge/Plataforma-Windows-blue)
![Lenguaje](https://img.shields.io/badge/Lenguaje-C%23-purple)
![Licencia](https://img.shields.io/badge/Licencia-All%20Rights%20Reserved-black)
![Contribuciones](https://img.shields.io/badge/Contribuciones-Cerradas-red)

---

## ⚠️ Aviso importante

> Este proyecto está **archivado y en estado obsoleto**. No se encuentra en mantenimiento activo.
> No se aceptan Pull Requests, Issues de nuevas funcionalidades ni contribuciones externas de ningún tipo.
> El repositorio se mantiene público únicamente con fines de consulta y referencia.

---

## 📋 Descripción

**Gestión Gimnasios** es una aplicación instalable para Windows que permite administrar las operaciones de un gimnasio. Incluye gestión de socios, exportación de informes a PDF y Excel, validación de acceso y cálculo de fórmulas de pliegues corporales.

---

## ✨ Funcionalidades

- 👤 Gestión de socios y usuarios
- 📊 Exportación de datos a **Excel** (mediante Microsoft Office Interop)
- 📄 Generación de informes en **PDF** (mediante iTextSharp)
- 🗄️ Base de datos local con **SQLite**
- 📐 Cálculo de **fórmulas de pliegues** corporales
- 🔐 Validación de acceso y licencia de la aplicación
- 🖥️ Publicación mediante **ClickOnce** para Windows

---

## 🛠️ Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# / .NET Framework | Lenguaje y framework principal |
| Windows Forms | Interfaz gráfica de escritorio |
| SQLite (`System.Data.SQLite`) | Base de datos local |
| iTextSharp | Generación de PDFs |
| Microsoft.Office.Interop.Excel | Exportación a Excel |
| ClickOnce | Sistema de publicación |

---

## 📁 Estructura del proyecto

```
AppGymFree/
├── AppGymFree/
│   ├── Form1.cs - Form7.cs      # Formularios de la interfaz
│   ├── GetConexion.cs           # Gestión de conexión a la base de datos
│   ├── CreateTablas.cs          # Creación de tablas en SQLite
│   ├── SelectDataBD.cs          # Consultas a la base de datos
│   ├── Exportar.cs              # Lógica de exportación PDF/Excel
│   ├── ValidarApp.cs            # Validación y licencia de la app
│   ├── MacAddress.cs            # Identificación del equipo por MAC
│   ├── FormulasPliegues.cs      # Cálculos de pliegues corporales
│   ├── Funciones.cs             # Funciones auxiliares generales
│   ├── CrearDirectorios.cs      # Gestión de directorios de la app
│   ├── RutUsuarioApp.cs         # Ruta del usuario en el sistema
│   ├── GetFileProfile.cs        # Gestión de perfil de usuario
│   ├── Program.cs               # Punto de entrada de la aplicación
│   ├── Properties/              # Configuración, recursos y ensamblado
│   ├── Resources/               # Imágenes y recursos visuales
│   └── Web References/          # Referencia a servicio web de accesos
├── .github/
│   └── CODEOWNERS
├── AppGymFree.sln
├── CONTRIBUTING.md
├── LICENSE
└── README.md
```

---

## 💻 Requisitos del sistema

- **Sistema operativo:** Windows 7 / 8 / 10
- **Framework:** .NET Framework 4.x
- **Visual Studio** 2017 o superior (para compilar y publicar)
- **Microsoft Office** instalado (solo si se usa la exportación a Excel)
- Arquitectura: x86 / x64 (ambas soportadas)

---

## 🚀 Compilación y publicación

El instalador no se distribuye directamente en este repositorio. Si deseas generarlo, puedes hacerlo desde Visual Studio:

1. Clona el repositorio
   ```bash
   git clone https://github.com/isaack3/AppGymFree.git
   ```
2. Abre `AppGymFree.sln` con Visual Studio
3. Restaura las dependencias si es necesario
4. Ve a **Build → Publish** para generar el instalador ClickOnce
5. El instalador se generará en `AppGymFree/publish/`

> ⚠️ La base de datos SQLite se genera automáticamente en el primer arranque. No es necesario configurarla manualmente.

> ⚠️ Las DLLs de SQLite e iTextSharp deben estar presentes en el directorio de compilación. Visual Studio las copia automáticamente al compilar.

---

## 🗄️ Base de datos

La aplicación utiliza **SQLite** como motor de base de datos local. Los ficheros de base de datos **no están incluidos en el repositorio** por razones de seguridad y privacidad. Se generan automáticamente al arrancar la aplicación por primera vez en el equipo del usuario.

---

## 📤 Exportación de datos

| Formato | Librería | Descripción |
|---|---|---|
| PDF | iTextSharp | Generación de informes y listados |
| Excel (.xlsx) | Office Interop | Exportación de tablas y datos |

---

## 🔐 Licencia

```
Copyright (c) 2019 Sebastián Campos (isaack3)
All Rights Reserved.

Queda expresamente prohibida la copia, distribución, modificación,
exhibición pública o uso comercial de este software, por cualquier medio,
sin el permiso escrito del autor.
```

---

## 👤 Autor

**Sebastián Campos**
GitHub: [@isaack3](https://github.com/isaack3)

---

## 🚫 Contribuciones

Este proyecto **no acepta contribuciones externas**.

- ❌ No se aceptan Pull Requests
- ❌ No se aceptan Issues de nuevas funcionalidades
- ❌ No se aceptan forks con intención de redistribución
- ⚠️ El proyecto está archivado y no tiene mantenimiento activo

Si detectas un problema de seguridad crítico, puedes contactar directamente al autor a través de GitHub.

---

*Proyecto archivado — Copyright (c) 2019 Sebastián Campos (isaack3)*
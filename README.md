
# Sistema de Gestión de Citas Médicas
Tarea Semana 4

## 📋 Modelos del Sistema

El sistema cuenta con 5 entidades principales:

1. **Doctor** - Gestiona los médicos del sistema
   - Vinculado con Identity para login
   - Cada doctor tiene sus propios pacientes

2. **Paciente** - Información de los pacientes
   - Cada paciente pertenece a un doctor específico
   - Tiene relación con su historia clínica

3. **HistoriaClinica** - Registro médico del paciente
   - Almacena tipo de sangre, alergias y condiciones médicas

4. **HorarioDisponible** - Horarios de atención por doctor
   - Define días y horas de disponibilidad

5. **Cita** - Agendamiento de citas médicas
   - Relaciona paciente con doctor
   - Usa enum para estados (Programada, Confirmada, Completada, etc.)

## 👤 Usuario Admin Automático

Al ejecutar la aplicación por primera vez, se crea automáticamente un usuario administrador:

- **Email:** `admin@medicore.com`
- **Contraseña:** `Admin123!`
- **Rol:** Admin

## 🎨 Estilos con Tailwind CSS

Se utilizó Tailwind CSS con un tema personalizado.

### Comando para compilar estilos:
Si los estilos no se ven correctamente, ejecutar:

```bash
npx tailwindcss -i ./wwwroot/css/site.css -o ./wwwroot/css/output.css --watch
```

## 🛠️ Tecnologías

![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp)
![HTML](https://img.shields.io/badge/HTML5-E34F26?style=flat&logo=html5)
![Tailwind](https://img.shields.io/badge/TailwindCSS-38B2AC?style=flat&logo=tailwind-css)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=flat&logo=javascript&logoColor=black)
![CSS](https://img.shields.io/badge/CSS3-1572B6?style=flat&logo=css3)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat&logo=mysql)

## 👨‍💻 Autor

- [@Marco Gonzalez](https://www.github.com/Marco-Gonzalez26)

# 🔗 Shortify Cloud

![CI Pipeline](https://github.com/marcetorterolo/shortify-cloud/actions/workflows/ci-cd.yml/badge.svg)
  
**Shortify Cloud** es un microservicio de alto rendimiento diseñado para la creación y redirección ultra-veloz de enlaces cortos (URL Shortener). El objetivo principal de este proyecto es servir como un modelo de referencia **Cloud-Native** balanceando las últimas prácticas de desarrollo en .NET junto con una estrategia DevOps robusta de contenedorización, aislamiento de redes y automatización de despliegues.

### 🎯 Objetivo del Proyecto
Resolver el problema de la latencia y persistencia masiva en sistemas de redirección mediante una arquitectura distribuida:
* **Persistencia:** Almacenamiento relacional transaccional robusto en MySQL.
* **Caché Distribuida:** Mitigación del cuello de botella de la base de datos utilizando Redis para resolver redirecciones en milisegundos.
* **Procesamiento Asíncrono:** Actualización de métricas de clicks en segundo plano (*Fire-and-Forget*) para priorizar la experiencia de usuario.

### 🛠️ Tech Stack & Herramientas
* **Backend:** .NET 9 (C#) con Minimal APIs y Entity Framework Core
* **Persistencia & Caché:** MySQL 8.0 & Redis 7.0 (Alpine)
* **Infraestructura & DevOps:** Docker, Docker Compose (Redes segmentadas), Multi-stage Dockerfiles y GitHub Actions (CI/CD)

---

## 📂 Estructura del Proyecto

```text
shortify-cloud/
├── .github/
│   └── workflows/
│       └── ci-cd.yml          # Pipeline de CI/CD (GitHub Actions)
├── docker/
│   ├── docker-compose.yml     # Orquestación del entorno de desarrollo local
│   └── Dockerfile             # Multi-stage Dockerfile optimizado para producción
├── src/                       # Código fuente de la aplicación
│   └── Shortify.API/
│       ├── Common/            # Extensores, utilitarios y convertidor Base62
│       ├── Data/              # EF Core DbContext, factoría de diseño y migraciones
│       ├── Entities/          # Modelos del dominio del sistema
│       ├── Features/          # Lógica de negocio segmentada por características
│       │   ├── CreateShortUrl/# Flujo completo de generación de enlaces cortos
│       │   └── RedirectUrl/   # Flujo completo de redirección y caché asíncrona
│       ├── appsettings.json
│       └── Program.cs         # Punto de entrada de la aplicación y configuración
├── tests/                     # Suite de pruebas automatizadas
│   └── Shortify.Tests/
├── README.md                  # Documentación principal del repositorio
└── SETUP-GUIDE.txt            # Instrucciones locales (Variables de entorno y Secretos)
```

## 🏛️ Decisiones de Arquitectura

El diseño de la solución se desmarca de las arquitecturas tradicionales en capas (Onion/Clean Architecture multiversión) para adoptar un enfoque Cloud-Native pragmático, maximizando el rendimiento físico en contenedores y el desacoplamiento del código.

```mermaid
graph TD
    A[Cliente / Request] --> B[Minimal API Endpoints]
    subgraph Vertical Slices
        B --> C[Feature: CreateShortUrl]
        B --> D[Feature: RedirectUrl]
    end
    C --> E[(MySQL DB)]
    C --> F[(Redis Cache)]
    D --> F
    D -.->|Background Task| E
```

### 1. Minimal APIs (.NET 9)
En lugar de utilizar controladores tradicionales (`ControllerBase`), los endpoints se exponen mediante **Minimal APIs**. 
* **Optimización Cloud-Native:** Al eliminar la sobrecarga de reflexión e inicialización del patrón MVC tradicional, la aplicación reduce drásticamente su *Startup time* y el consumo de memoria RAM en frío.
* **Containers & Serverless:** Esto optimiza el rendimiento del contenedor Docker, permitiendo un auto-escalado (ej. en Kubernetes o AWS ECS) significativamente más veloz ante picos de tráfico.

### 2. Vertical Slice Architecture
La estructura interna dentro de `src/Features/` organiza el código en función de las **características del negocio (features)** y no de los componentes técnicos (capas horizontales).

* **Cohesión:** Cada feature (`CreateShortUrl` y `RedirectUrl`) vive en su propia carpeta autocontenida junto con sus Requests, Responses y lógica de negocio.
* **Mantenibilidad:** Modificar o extender un endpoint no requiere navegar por múltiples proyectos de biblioteca de clases (Data, Domain, Services). Se reduce el acoplamiento y se respeta el Principio de Responsabilidad Única a nivel de componente.

---


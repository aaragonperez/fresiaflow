# CLAUDE.md - Guía para Asistentes de IA en FresiaFlow

**Última Actualización**: 2026-01-22
**Versión**: 1.0

Este documento proporciona una guía completa para asistentes de IA que trabajan con el código de FresiaFlow. Cubre arquitectura, convenciones, flujos de trabajo y patrones clave que deben seguirse.

---

## Tabla de Contenidos

- [Visión General del Proyecto](#visión-general-del-proyecto)
- [Estructura del Código](#estructura-del-código)
- [Principios de Arquitectura](#principios-de-arquitectura)
- [Stack Tecnológico](#stack-tecnológico)
- [Flujos de Trabajo de Desarrollo](#flujos-de-trabajo-de-desarrollo)
- [Convenciones de Testing](#convenciones-de-testing)
- [Convenciones de Git](#convenciones-de-git)
- [Estructura de la API](#estructura-de-la-api)
- [Modelo de Dominio](#modelo-de-dominio)
- [Orquestación de IA](#orquestación-de-ia)
- [Convenciones Importantes](#convenciones-importantes)
- [Anti-Patrones a Evitar](#anti-patrones-a-evitar)
- [Referencia de Ubicaciones de Archivos](#referencia-de-ubicaciones-de-archivos)
- [Referencia Rápida de Comandos](#referencia-rápida-de-comandos)

---

## Visión General del Proyecto

**FresiaFlow** es un sistema de secretaría administrativa virtual para micro-pymes, enfocado en la gestión de facturas, conciliación bancaria y automatización de tareas usando IA.

**Capacidades Principales:**
- Gestión de facturas (carga de PDF, extracción OCR, validación)
- Sincronización de transacciones bancarias vía Open Banking (TrueLayer)
- Conciliación bancaria con facturas
- Gestión de tareas diarias
- Orquestación de IA con OpenAI API (clasificación de documentos, extracción, chat)
- RAG (Retrieval-Augmented Generation) - **Arquitectura preparada, implementación pendiente**
- Sincronización con OneDrive para ingesta de facturas
- Notificaciones por WhatsApp vía Meta API
- Módulo contable completo con asientos contables

**Idioma Principal**: Español (para conceptos de dominio, documentación y contenido para usuarios)
**Idioma de Código**: Inglés (para código, comentarios y documentación técnica)

---

## Estructura del Código

```
/home/user/fresiaflow/
├── src/                              # Backend (C# / ASP.NET Core 8.0)
│   ├── FresiaFlow.Domain/            # Dominio puro (SIN dependencias externas)
│   │   ├── Invoices/                 # Agregados de factura
│   │   ├── InvoicesReceived/         # Facturas recibidas
│   │   ├── Banking/                  # Cuentas bancarias y transacciones
│   │   ├── Accounting/               # Asientos contables
│   │   ├── Reconciliation/           # Conciliación bancaria
│   │   ├── Tasks/                    # Tareas diarias
│   │   └── Shared/                   # Objetos de valor (Money, DateRange)
│   │
│   ├── FresiaFlow.Application/       # Casos de uso, puertos, orquestación
│   │   ├── UseCases/                 # Casos de uso de aplicación
│   │   │   ├── Invoices/
│   │   │   ├── Banking/
│   │   │   ├── Accounting/
│   │   │   ├── Dashboard/
│   │   │   └── Tasks/
│   │   ├── Ports/                    # Interfaces de puertos (salida y entrada)
│   │   │   ├── Outbound/             # Dependencias externas (repos, servicios)
│   │   │   └── Inbound/              # Contratos de casos de uso
│   │   └── Services/                 # Servicios de aplicación (orquestador IA)
│   │
│   ├── FresiaFlow.Adapters/          # Implementaciones de puertos
│   │   ├── Inbound/                  # Controladores API, DTOs
│   │   │   └── Api/Controllers/
│   │   └── Outbound/                 # Repositorio, OpenAI, Banking, etc.
│   │       ├── Persistence/          # EF Core + PostgreSQL
│   │       ├── OpenAI/               # Extracción de facturas, chat
│   │       ├── Storage/              # Sistema de archivos
│   │       ├── Banking/              # Integración TrueLayer
│   │       ├── Pdf/                  # Extracción de texto PdfPig
│   │       ├── Excel/                # Importación/exportación
│   │       ├── OneDrive/             # Servicio de sincronización
│   │       ├── WhatsApp/             # Meta API
│   │       └── Rag/                  # Vector store
│   │
│   ├── FresiaFlow.Infrastructure/    # Configuración DI
│   │   └── DependencyInjection.cs    # Configuración central de DI
│   │
│   ├── FresiaFlow.Api/               # Punto de entrada ASP.NET Core
│   │   ├── Program.cs
│   │   ├── appsettings.json          # Configuración
│   │   └── appsettings.Development.json
│   │
│   └── FresiaFlow.Tests/             # Tests unitarios e integración
│       ├── Domain/
│       ├── Application/
│       └── Adapters/
│
├── apps/                             # Aplicaciones frontend
│   ├── fresiaflow-web/               # Aplicación web Angular 17
│   │   ├── domain/                   # Modelos de dominio (TypeScript)
│   │   ├── ports/                    # Interfaces de puertos
│   │   ├── application/              # Facades
│   │   ├── infrastructure/           # Adaptadores HTTP, servicios
│   │   │   └── api/                  # Implementaciones de API
│   │   └── ui/                       # Componentes Angular
│   │       ├── components/
│   │       ├── pages/
│   │       └── layout/
│   │
│   └── fresiaflow-mobile/            # Ionic + Angular (scaffolding)
│
├── docs/                             # Documentación completa
│   ├── 01-usuarios/                  # Guías para usuarios finales
│   ├── 02-setup/                     # Instalación y configuración
│   ├── 03-api/                       # Documentación de API
│   ├── 04-funcionalidades/           # Módulos de funcionalidades
│   ├── 05-desarrollo/                # Guías para desarrolladores
│   └── 06-agentes/                   # Documentación de agentes IA
│       ├── ARQ.md                    # Arquitecto Hexagonal
│       ├── DOM.md                    # Experto en Dominio
│       ├── INT.md                    # Ingeniero de Integración
│       ├── IA.md                     # Especialista en IA
│       ├── REV.md                    # Revisor de Código
│       ├── COG.md                    # Optimizador Cognitivo
│       ├── PO.md                     # Product Owner
│       ├── DOC.md                    # Especialista en Documentación
│       └── AYU.md                    # Generador de Ayuda
│
├── .cursor/                          # Configuración Cursor IDE
│   ├── rules.md                      # Reglas de enrutamiento de agentes
│   └── prompts.md                    # Plantillas de prompts
│
├── docker-compose.yml                # Orquestación multi-contenedor
├── README.md                         # Visión general del proyecto
├── README.Docker.md                  # Guía de configuración Docker
└── FresiaFlow.sln                    # Solución de Visual Studio
```

---

## Principios de Arquitectura

FresiaFlow sigue **estrictamente la Arquitectura Hexagonal (Puertos y Adaptadores)**. Estos principios son NO NEGOCIABLES:

### 1. Capa de Dominio Pura

**REGLA CRÍTICA**: La capa de Dominio tiene CERO dependencias externas.

- ❌ NO Entity Framework
- ❌ NO HTTP/ASP.NET
- ❌ NO OpenAI
- ❌ NO librerías de base de datos
- ❌ NO paquetes NuGet externos (excepto primitivos)
- ✅ SOLO clases C# puras, objetos de valor y reglas de negocio

**Por qué**: Asegura que la lógica de negocio es testeable, mantenible e independiente de cambios en infraestructura.

**Archivo**: `/home/user/fresiaflow/src/FresiaFlow.Domain/`

### 2. Patrón de Puertos y Adaptadores

**Puertos de Salida (Outbound)** (Aplicación → Infraestructura):
- Definidos como interfaces en `FresiaFlow.Application/Ports/Outbound/`
- Implementados en `FresiaFlow.Adapters/Outbound/`
- Ejemplos: `IInvoiceRepository`, `IOpenAIClient`, `IBankProvider`, `IFileStorage`

**Puertos de Entrada (Inbound)** (Infraestructura → Aplicación):
- Definidos como interfaces en `FresiaFlow.Application/Ports/Inbound/`
- Contratos de casos de uso (ej., `IUploadInvoiceUseCase`)
- Implementados por casos de uso en `FresiaFlow.Application/UseCases/`

**Adaptadores**:
- Entrada: Controladores en `FresiaFlow.Adapters/Inbound/Api/Controllers/`
- Salida: Implementaciones en `FresiaFlow.Adapters/Outbound/`

### 3. Flujo de Dependencias

```
FresiaFlow.Domain         ← SIN importaciones de otras capas
    ↑
FresiaFlow.Application    ← Importa solo Domain
    ↑
FresiaFlow.Adapters       ← Importa Application, implementa puertos
FresiaFlow.Infrastructure ← Conecta todo
    ↑
FresiaFlow.Api            ← Punto de entrada (Program.cs)
```

### 4. Estructura Hexagonal Frontend (Adaptada)

El frontend Angular sigue un patrón hexagonal adaptado:

```
domain/         → Modelos de datos (Invoice, Task, Dashboard)
ports/          → Interfaces de puertos (InvoiceApiPort, TaskApiPort)
application/    → Facades (InvoiceFacade, TaskFacade) - orquestación
infrastructure/ → Adaptadores HTTP, servicios (implementa puertos)
ui/             → Componentes, páginas, layout (presentación)
```

### 5. Sin Lógica de Negocio en Controladores o Componentes

**Backend**: Los controladores SOLO delegan a casos de uso. Sin lógica de negocio.
**Frontend**: Los componentes SOLO llaman a facades. Sin lógica de negocio.

### 6. IA como Orquestador, No como Tomador de Decisiones

**CRÍTICO**: La IA NO toma decisiones de negocio ni aplica reglas contables.

- La IA extrae datos de documentos (OCR, clasificación)
- La IA asiste con consultas en lenguaje natural
- Las reglas de negocio son DETERMINISTAS y viven en Domain/Application
- La validación ocurre DESPUÉS de la extracción de IA usando reglas de dominio

---

## Stack Tecnológico

### Backend

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| .NET | 8.0 | Framework backend |
| ASP.NET Core | 8.0 | Web API |
| Entity Framework Core | 8.0 | ORM |
| PostgreSQL | 16 | Base de datos |
| Npgsql | Latest | Proveedor PostgreSQL |
| OpenAI API | Latest | LLM para extracción y chat |
| PdfPig | Latest | Extracción de texto de PDF |
| ClosedXML / EPPlus | Latest | Importación/exportación Excel |
| SignalR | 8.0 | WebSocket en tiempo real |
| xUnit / NUnit | Latest | Framework de testing |

**Paquetes NuGet Clave**:
- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Microsoft.EntityFrameworkCore.Design`
- `OpenAI` (SDK oficial)
- `PdfPig`
- `ClosedXML`
- `Microsoft.AspNetCore.SignalR`

### Frontend

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| Angular | 17.0 | Framework frontend |
| TypeScript | 5.2 | JavaScript tipado |
| RxJS | 7.8 | Programación reactiva |
| PrimeNG | 17.18 | Librería de componentes UI |
| PrimeIcons | Latest | Librería de iconos |
| Cypress | 15.8 | Testing E2E |

**Comandos Frontend**:
```bash
cd apps/fresiaflow-web
npm install
npm start              # ng serve con proxy
npm run build          # Build de producción
npm run e2e            # Tests E2E Cypress
npm run e2e:headless   # Cypress sin interfaz
```

### Infraestructura

- **Base de Datos**: PostgreSQL 16 Alpine (Docker)
- **Servidor Web**: nginx (para Angular en Docker)
- **Contenedorización**: Docker + Docker Compose
- **Control de Versiones**: Git

### Servicios Externos

- **OpenAI API**: GPT-4o, GPT-4o-mini
- **TrueLayer**: Open Banking AIS (Account Information Services)
- **Meta WhatsApp API**: Notificaciones
- **OneDrive API**: Sincronización de archivos

---

## Flujos de Trabajo de Desarrollo

### Desarrollo Backend

**1. Migraciones de Base de Datos**

```bash
# Crear migración
cd /home/user/fresiaflow
dotnet ef migrations add NombreMigracion \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Aplicar migración
dotnet ef database update \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Revertir migración
dotnet ef database update NombreMigracionAnterior \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api
```

**IMPORTANTE**: Las migraciones se aplican automáticamente al iniciar la API en `Program.cs`.

**2. Ejecutar Backend**

```bash
cd /home/user/fresiaflow/src/FresiaFlow.Api
dotnet run
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
```

**3. Ejecutar Tests**

```bash
cd /home/user/fresiaflow/src/FresiaFlow.Tests
dotnet test
```

### Desarrollo Frontend

**1. Servidor de Desarrollo**

```bash
cd /home/user/fresiaflow/apps/fresiaflow-web
npm install
npm start  # Usa proxy.conf.json para proxy de /api/* a localhost:5000
# Frontend: http://localhost:4200
```

**2. Build**

```bash
npm run build  # Build de producción → dist/fresiaflow-web
```

**3. Tests E2E**

```bash
npm run e2e            # Abre interfaz de Cypress
npm run e2e:headless   # Ejecuta tests sin interfaz
```

**Archivos de Test**: `/home/user/fresiaflow/apps/fresiaflow-web/cypress/e2e/`

### Flujo de Trabajo Docker

**Iniciar todos los servicios**:
```bash
cd /home/user/fresiaflow
docker-compose up -d
```

**Acceso**:
- Frontend: http://localhost:4200
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- PostgreSQL: localhost:5432 (usuario: postgres, contraseña: Fresia_31)

**Reconstruir**:
```bash
docker-compose up -d --build
```

**Logs**:
```bash
docker-compose logs -f api
docker-compose logs -f web
docker-compose logs -f postgres
```

**Detener**:
```bash
docker-compose down        # Mantiene volúmenes
docker-compose down -v     # Elimina volúmenes (BORRA LA BASE DE DATOS)
```

---

## Convenciones de Testing

### Testing Backend

**Ubicación**: `/home/user/fresiaflow/src/FresiaFlow.Tests/`

**Estructura**:
```
FresiaFlow.Tests/
├── Domain/              # Tests de entidades de dominio
│   ├── InvoiceTests.cs
│   ├── InvoiceRulesTests.cs
│   └── MoneyTests.cs
├── Application/         # Tests de casos de uso
│   ├── UploadInvoiceUseCaseTests.cs
│   └── DashboardUseCaseTests.cs
└── Adapters/            # Tests de adaptadores
    ├── TasksControllerTests.cs
    └── SignalRSyncProgressNotifierTests.cs
```

**Patrones**:
- Usar **patrón AAA**: Arrange (Preparar), Act (Actuar), Assert (Verificar)
- Mockear dependencias externas (repositorios, servicios)
- Testear reglas de negocio en tests de Domain
- Testear orquestación en tests de Application
- Testear comportamiento HTTP en tests de Adapter

**Framework**: xUnit o NUnit (verificar archivos de test existentes)

### Testing Frontend

**Ubicación**: `/home/user/fresiaflow/apps/fresiaflow-web/cypress/e2e/`

**Archivos de Tests E2E**:
- `navigation.cy.ts` - Navegación entre páginas
- `invoices.cy.ts` - Gestión de facturas
- `dashboard.cy.ts` - Renderizado de dashboard
- `accounting.cy.ts` - Operaciones contables
- `accounting-complete.cy.ts` - Flujos contables completos
- `banking.cy.ts` - Funcionalidades bancarias
- `tasks.cy.ts` - Gestión de tareas
- `settings.cy.ts` - Configuración

**Ejecutar Tests**:
```bash
npm run e2e            # Interfaz interactiva de Cypress
npm run e2e:headless   # Modo sin interfaz
npm run e2e:electron   # Navegador Electron
```

---

## Convenciones de Git

### Estrategia de Ramas

**Rama Actual**: `claude/add-claude-documentation-m6l3I`

**Nomenclatura de Ramas**:
- Ramas de funcionalidad: `claude/<nombre-descriptivo>-<id-sesion>`
- Deben comenzar con `claude/` y terminar con el ID de sesión para permisos de push

### Mensajes de Commit

**Estilo**: Claros, descriptivos, orientados a la acción

**Ejemplos del Historial**:
```
✅ Update architectural review agent documentation
✅ Actualizar .gitignore para excluir .angular/
✅ Resolver conflicto de merge y excluir videos de Cypress del repositorio
✅ Update Docker configuration and Angular build settings: remove version from docker-compose.yml, adjust budget limits in angular.json, and enhance Dockerfile to handle Angular 17 output directory changes for improved deployment.
✅ Add Docker support for FresiaFlow: include Dockerfile and docker-compose.yml for API, web, and PostgreSQL services. Create .dockerignore files for both API and Angular frontend. Update README.Docker.md with setup instructions and service details.
```

**Convenciones**:
- Inglés o español (ambos aceptables)
- Tiempo presente ("Add feature" no "Added feature")
- Descriptivo y conciso
- Cambios importantes mencionados explícitamente
- Referencias a componentes relacionados

### .gitignore

**Ignorados**:
- .NET: `bin/`, `obj/`, `*.dll`, `*.exe`, `*.pdb`
- Node: `node_modules/`, `dist/`, `.angular/`
- IDEs: `.vscode/`, `.idea/`, `*.swp`
- Entorno: `.env`, `appsettings.*.json` (excepto archivos de ejemplo)
- Uploads: `uploads/`, `incoming-invoices/`, `processed/`, `*.pdf`
- Cypress: `cypress/videos/`, `cypress/screenshots/`

### Requisitos de Push

**CRÍTICO**: Push con flag `-u` y nombre de rama correcto:

```bash
git push -u origin claude/add-claude-documentation-m6l3I
```

**Si el push falla (errores de red)**: Reintentar hasta 4 veces con backoff exponencial (2s, 4s, 8s, 16s).

**Para fetch/pull**: Hacer fetch de ramas específicas cuando sea posible:
```bash
git fetch origin claude/add-claude-documentation-m6l3I
git pull origin claude/add-claude-documentation-m6l3I
```

---

## Estructura de la API

### Controladores

**Ubicación**: `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/`

**Controladores Clave**:

1. **InvoicesController** (`/api/invoices`)
   - `GET /api/invoices` - Listar todas (filtros: year, quarter, supplier, paymentType)
   - `GET /api/invoices/{id}` - Obtener por ID
   - `POST /api/invoices/upload` - Subir PDF
   - `PUT /api/invoices/{id}` - Actualizar factura
   - `PATCH /api/invoices/{id}/supplier` - Actualizar proveedor
   - `DELETE /api/invoices/{id}` - Eliminar
   - `GET /api/invoices/{id}/download` - Descargar archivo original
   - `GET /api/invoices/export` - Exportar a Excel
   - `POST /api/invoices/chat` - Chat sobre facturas

2. **AccountingController** (`/api/accounting`)
   - `GET /api/accounting/entries` - Obtener asientos
   - `POST /api/accounting/entries` - Crear asiento
   - `PUT /api/accounting/entries/{id}` - Actualizar
   - `POST /api/accounting/generate` - Generar desde facturas

3. **BankingController** (`/api/banking`)
   - Sincronizar transacciones bancarias

4. **TasksController** (`/api/tasks`)
   - CRUD para tareas diarias

5. **DashboardController** (`/api/dashboard`)
   - Métricas del dashboard

6. **ChatController** (`/api/chat`)
   - Orquestación de chat con IA

7. **OneDriveSyncController** (`/api/onedrive`)
   - Sincronización con OneDrive

8. **SettingsController** (`/api/settings`)
   - Configuración del sistema

### Hub SignalR

**Hub**: `SyncProgressHub`
**Propósito**: Notificaciones de progreso en tiempo real para:
- Procesamiento OCR
- Sincronización OneDrive
- Generación contable
- Operaciones de larga duración

**Uso**: El frontend se suscribe a eventos de progreso.

### DTOs

**Ubicación**: `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Dtos/`

**Patrón**: DTOs de request/response separados de las entidades de dominio.

---

## Modelo de Dominio

### Entidades Principales

**Ubicación**: `/home/user/fresiaflow/src/FresiaFlow.Domain/`

#### 1. InvoiceReceived (Facturas Recibidas)

**Archivo**: `InvoicesReceived/InvoiceReceived.cs`

**Propiedades Clave**:
- `Id` (Guid)
- `InvoiceNumber` (string)
- `IssueDate` (DateTime)
- `ReceivedDate` (DateTime)
- `SupplierName`, `SupplierTaxId`, `SupplierAddress`
- `SubtotalAmount`, `TaxAmount`, `IrpfAmount`, `TotalAmount` (Money)
- `PaymentType` (enum: Bank/Cash)
- `Payments` (colección)
- `Lines` (colección de InvoiceReceivedLine)
- `Origin`, `OriginalFilePath`, `ProcessedFilePath`
- `ExtractionConfidence` (double)

**Reglas de Negocio**:
- Todas las facturas se contabilizan desde la recepción (sin estado "pendiente")
- Manejo de IRPF (retención fiscal) para servicios profesionales
- Validación de IVA
- Integridad temporal (IssueDate ≤ ReceivedDate)

#### 2. AccountingEntry

**Archivo**: `Accounting/AccountingEntry.cs`

**Propósito**: Asientos contables con líneas enlazadas a facturas.

**Propiedades Clave**:
- `Id`, `EntryNumber`, `EntryDate`
- `Description`
- `Lines` (colección de AccountingEntryLine con Debe/Haber)
- `InvoiceReceivedId` (referencia opcional)

#### 3. BankTransaction

**Archivo**: `Banking/BankTransaction.cs`

**Propósito**: Transacciones de APIs de Open Banking para conciliación.

**Propiedades Clave**:
- `Id`, `TransactionId` (externo)
- `BankAccountId`
- `Date`, `Amount`, `Description`
- `Merchant`, `Category`

#### 4. Task

**Archivo**: `Tasks/Task.cs`

**Propósito**: Gestión de tareas diarias.

**Propiedades Clave**:
- `Id`, `Title`, `Description`
- `Status` (enum: Pending/InProgress/Completed)
- `Priority`, `DueDate`

#### 5. Money (Objeto de Valor)

**Archivo**: `Shared/Money.cs`

**Propósito**: Encapsular moneda e importe.

**Características**:
- Valor decimal + código de moneda
- Sobrecarga de operadores (suma, resta)
- Inmutable después de creación

### Modelo Contable

**PRINCIPIO CRÍTICO**: Todas las facturas se contabilizan desde su recepción.

- NO hay estado "pendiente" o "en proceso"
- Las facturas entran al sistema ya contabilizadas
- Manejo de IRPF para retenciones fiscales
- Desglose de IVA por línea de detalle

**Conceptos Fiscales Españoles**:
- **IRPF**: Impuesto sobre la Renta de las Personas Físicas (retención de impuestos)
- **IVA**: Impuesto sobre el Valor Añadido
- **CIF/NIF**: Números de identificación fiscal (Código de Identificación Fiscal / Número de Identificación Fiscal)

---

## Orquestación de IA

### Pipeline de OpenAI

**Ubicación**: `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/OpenAI/`

**Pipeline Multi-Etapa**:

1. **OCR Base** (PdfPig)
   - Extrae texto + layout (bounding boxes)
   - Cachea en tabla `InvoiceProcessingSnapshot`
   - Reutiliza para múltiples intentos de extracción

2. **Clasificación de Documentos** (Modelo Ligero)
   - Modelo: `gpt-4o-mini`
   - Identifica: tipo de documento, idioma, proveedor
   - Rápido y económico

3. **Extracción de Factura** (IA Completa)
   - Modelo: `gpt-4o-mini` (fallback: `gpt-4o`)
   - Prompts sofisticados en `appsettings.json` (>1000 líneas)
   - Específico para español:
     - Normalización CIF/NIF
     - Manejo de IRPF
     - Conversión de formato de fechas (DD/MM/YYYY)
     - Desglose de IVA

4. **Validación** (Determinista)
   - Las reglas de negocio validan totales
   - Verifica cálculos de IVA
   - Integridad temporal
   - Si confianza < umbral → reintenta con modelo costoso

5. **Auditoría Humana**
   - Facturas de baja confianza marcadas para revisión

### Orquestador de IA

**Clase**: `FresiaFlowOrchestrator`
**Ubicación**: `FresiaFlow.Application/Services/`

**Responsabilidades**:
- Enrutar consultas de usuario a herramientas apropiadas
- Llamar a OpenAI API con salidas estructuradas
- Gestionar contexto de conversación
- Invocar casos de uso de dominio vía llamada a herramientas

**Router**: `FresiaFlowRouter` - Determina qué agente/herramienta usar.

**Tool Registry**: `ToolRegistry` - Mapea nombres de herramientas a casos de uso.

### Prompts

**Ubicación**: `appsettings.json` → `OpenAi:InvoiceExtractionPrompt`

**Características Clave del Prompt**:
- Instrucciones detalladas en español
- Lógica de extracción de IRPF
- Desglose línea por línea de IVA
- Identificación de proveedor con CIF/NIF
- Conversión de fechas desde formato español
- Puntuación de confianza

### RAG (Retrieval-Augmented Generation)

**Estado**: ⚠️ **ARQUITECTURA PREPARADA - IMPLEMENTACIÓN PENDIENTE**

**Propósito**: Recuperar procedimientos/documentos internos para aumentar respuestas de IA.

**Lo que SÍ está implementado**:
- ✅ Puerto `IVectorStore` definido (`Application/Ports/Outbound/IVectorStore.cs`)
- ✅ Métodos: `StoreDocumentAsync`, `SearchSimilarAsync`, `DeleteDocumentAsync`
- ✅ Adaptador `VectorStoreAdapter` creado (`Adapters/Outbound/Rag/`)
- ✅ Registrado en DI (`Infrastructure/DependencyInjection.cs`)
- ✅ Integrado en `FresiaFlowOrchestrator` y `ProposeDailyPlanUseCase`

**Lo que NO está implementado (código stub)**:
- ❌ Base de datos vectorial real (solo `Dictionary` en memoria)
- ❌ Generación de embeddings con OpenAI API (retorna array vacío)
- ❌ Búsqueda semántica real (retorna documentos aleatorios con score fijo 0.85)
- ❌ Ingesta de procedimientos internos
- ❌ Cálculo de similitud coseno

**Próximos Pasos para Implementación**:
1. Elegir base de datos vectorial: Pinecone, Weaviate, Qdrant, o pgvector (extensión PostgreSQL)
2. Implementar llamadas a OpenAI Embeddings API (`text-embedding-ada-002`)
3. Crear proceso de ingesta de documentos internos
4. Implementar búsqueda semántica con similitud coseno real

**Ubicación**: `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/Rag/VectorStoreAdapter.cs`

---

## Convenciones Importantes

### 1. Convenciones de Namespace

**Namespace Raíz**: `FresiaFlow`

**Estructura**:
```
FresiaFlow.Domain
FresiaFlow.Domain.Invoices
FresiaFlow.Domain.InvoicesReceived
FresiaFlow.Application
FresiaFlow.Application.UseCases.Invoices
FresiaFlow.Adapters
FresiaFlow.Adapters.Inbound.Api.Controllers
FresiaFlow.Adapters.Outbound.Persistence
FresiaFlow.Infrastructure
FresiaFlow.Api
```

### 2. Convenciones de Nomenclatura

**Backend (C#)**:
- PascalCase para clases, métodos, propiedades
- camelCase para parámetros, variables locales
- Interfaces comienzan con `I` (ej., `IInvoiceRepository`)
- Casos de uso terminan con `UseCase` (ej., `UploadInvoiceUseCase`)
- Puertos claramente nombrados (ej., `IOpenAIClient`, `IBankProvider`)

**Frontend (TypeScript/Angular)**:
- PascalCase para clases, interfaces, tipos
- camelCase para métodos, propiedades, variables
- Kebab-case para nombres de archivo (ej., `invoice-list.component.ts`)
- Facades terminan con `Facade` (ej., `InvoiceFacade`)
- Puertos terminan con `Port` (ej., `InvoiceApiPort`)

### 3. Organización de Archivos

**Backend**:
- Una clase por archivo
- Nombre de archivo coincide con nombre de clase
- Clases relacionadas en el mismo subdirectorio

**Frontend**:
- Componente = `.component.ts` + `.component.html` + `.component.css`
- Servicios = `.service.ts`
- Modelos = `.model.ts` (en `domain/`)

### 4. Configuración

**Estructura de appsettings.json**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;..."
  },
  "OpenAi": {
    "ApiKey": "...",
    "Model": "gpt-4o-mini",
    "FallbackModel": "gpt-4o",
    "InvoiceExtractionPrompt": "..."
  },
  "Banking": {
    "Provider": "TrueLayer",
    "ClientId": "...",
    "ClientSecret": "..."
  },
  "Storage": {
    "UploadPath": "./uploads",
    "IncomingInvoicesPath": "./incoming-invoices",
    "ProcessedPath": "./processed"
  }
}
```

**IMPORTANTE**: Nunca hacer commit de secretos a git. Usar `appsettings.Development.json` (gitignoreado) para secretos locales.

### 5. Manejo de Errores

**Backend**:
- Usar excepciones para casos excepcionales
- Retornar results/DTOs para resultados esperados
- Loguear errores con contexto
- Retornar códigos de estado HTTP apropiados (400, 404, 500)

**Frontend**:
- Usar operadores RxJS para manejo de errores (`catchError`)
- Mostrar mensajes amigables al usuario
- Loguear errores en consola en desarrollo

### 6. Logging

**Backend**: Usar `ILogger<T>` de Microsoft.Extensions.Logging

```csharp
private readonly ILogger<InvoicesController> _logger;

_logger.LogInformation("Uploading invoice {FileName}", fileName);
_logger.LogError(ex, "Error uploading invoice {FileName}", fileName);
```

**Frontend**: Usar `console.log`, `console.warn`, `console.error`

### 7. Inyección de Dependencias

**Backend**: Todas las dependencias inyectadas vía constructor en `DependencyInjection.cs`

**Patrón de Registro**:
```csharp
// Repositorios (Scoped)
services.AddScoped<IInvoiceRepository, InvoiceRepository>();

// Servicios (Scoped)
services.AddScoped<IUploadInvoiceUseCase, UploadInvoiceUseCase>();

// Hosted Services (Singleton)
services.AddHostedService<FileSystemInvoiceWatcherService>();

// HttpClient factories
services.AddHttpClient<IOpenAIClient, OpenAIClient>();
```

**Frontend**: Usar inyección de dependencias de Angular (`@Injectable()`)

---

## Anti-Patrones a Evitar

### 1. Romper la Arquitectura Hexagonal

❌ **NO HACER**:
- Importar EF Core en Domain
- Poner lógica de negocio en Controllers
- Referenciar infraestructura desde Domain
- Crear dependencias circulares

✅ **HACER**:
- Mantener Domain puro
- Usar puertos para dependencias externas
- Delegar a casos de uso desde Controllers

### 2. Sobre-Ingeniería

❌ **NO HACER**:
- Crear abstracciones para código de un solo uso
- Añadir funcionalidades no solicitadas
- Diseñar para requisitos futuros hipotéticos
- Crear helpers/utilidades para operaciones únicas

✅ **HACER**:
- Mantenerlo simple
- Añadir complejidad solo cuando sea necesario
- Refactorizar cuando emergen patrones (no antes)

### 3. IA Decidiendo Reglas de Negocio

❌ **NO HACER**:
- Dejar que OpenAI determine reglas contables
- Confiar en salidas de IA sin validación
- Usar IA para cálculos o decisiones críticas

✅ **HACER**:
- Usar IA para extracción y clasificación
- Validar salidas de IA con reglas deterministas
- Mantener lógica de negocio en Domain/Application

### 4. Magia Implícita

❌ **NO HACER**:
- Usar reflexión para rutas críticas
- Crear automatizaciones "mágicas" sin trazabilidad
- Ocultar lógica importante en atributos/decoradores

✅ **HACER**:
- Preferir código explícito
- Hacer flujos rastreables
- Documentar comportamiento no obvio

### 5. Mala Higiene de Commits

❌ **NO HACER**:
- Hacer commit de secretos o credenciales
- Hacer push a rama incorrecta
- Usar mensajes de commit vagos ("fix", "update")
- Hacer commit de archivos generados (bin/, dist/, node_modules/)

✅ **HACER**:
- Usar mensajes de commit descriptivos
- Verificar rama antes de hacer push
- Revisar .gitignore regularmente
- Mantener commits enfocados y atómicos

---

## Referencia de Ubicaciones de Archivos

### Archivos Backend Principales

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/FresiaFlow.sln` | Solución de Visual Studio |
| `/home/user/fresiaflow/src/FresiaFlow.Api/Program.cs` | Punto de entrada |
| `/home/user/fresiaflow/src/FresiaFlow.Api/appsettings.json` | Configuración |
| `/home/user/fresiaflow/src/FresiaFlow.Infrastructure/DependencyInjection.cs` | Configuración DI |

### Entidades de Dominio

| Ruta | Entidad |
|------|---------|
| `/home/user/fresiaflow/src/FresiaFlow.Domain/InvoicesReceived/InvoiceReceived.cs` | Modelo de factura |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Accounting/AccountingEntry.cs` | Asiento contable |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Banking/BankTransaction.cs` | Transacción bancaria |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Tasks/Task.cs` | Modelo de tarea |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Shared/Money.cs` | Objeto de valor Money |

### Casos de Uso

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Invoices/` | Casos de uso de facturas |
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Accounting/` | Casos de uso contables |
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Banking/` | Casos de uso bancarios |
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Tasks/` | Casos de uso de tareas |

### Controladores

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/InvoicesController.cs` | API de facturas |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/AccountingController.cs` | API contable |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/BankingController.cs` | API bancaria |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/TasksController.cs` | API de tareas |

### Base de Datos

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/Persistence/FresiaFlowDbContext.cs` | DbContext de EF Core |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/Persistence/Migrations/` | Migraciones de BD |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/Persistence/Repositories/` | Implementaciones de repositorios |

### Frontend

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/apps/fresiaflow-web/domain/` | Modelos TypeScript |
| `/home/user/fresiaflow/apps/fresiaflow-web/ports/` | Interfaces de puertos |
| `/home/user/fresiaflow/apps/fresiaflow-web/application/` | Facades |
| `/home/user/fresiaflow/apps/fresiaflow-web/infrastructure/api/` | Adaptadores HTTP |
| `/home/user/fresiaflow/apps/fresiaflow-web/ui/` | Componentes Angular |

### Tests

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/src/FresiaFlow.Tests/Domain/` | Tests de dominio |
| `/home/user/fresiaflow/src/FresiaFlow.Tests/Application/` | Tests de casos de uso |
| `/home/user/fresiaflow/src/FresiaFlow.Tests/Adapters/` | Tests de adaptadores |
| `/home/user/fresiaflow/apps/fresiaflow-web/cypress/e2e/` | Tests E2E |

### Documentación

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/docs/01-usuarios/` | Guías de usuario |
| `/home/user/fresiaflow/docs/02-setup/` | Guías de configuración |
| `/home/user/fresiaflow/docs/03-api/` | Documentación de API |
| `/home/user/fresiaflow/docs/04-funcionalidades/` | Documentación de funcionalidades |
| `/home/user/fresiaflow/docs/05-desarrollo/` | Guías de desarrollo |
| `/home/user/fresiaflow/docs/06-agentes/` | Documentación de agentes IA |

### Configuración

| Ruta | Propósito |
|------|-----------|
| `/home/user/fresiaflow/.cursor/rules.md` | Reglas de enrutamiento de agentes |
| `/home/user/fresiaflow/.cursor/prompts.md` | Prompts de agentes |
| `/home/user/fresiaflow/docker-compose.yml` | Orquestación Docker |
| `/home/user/fresiaflow/apps/fresiaflow-web/proxy.conf.json` | Configuración proxy frontend |
| `/home/user/fresiaflow/apps/fresiaflow-web/angular.json` | Configuración Angular |

---

## Referencia Rápida de Comandos

### Backend

```bash
# Ejecutar API
cd /home/user/fresiaflow/src/FresiaFlow.Api
dotnet run

# Ejecutar tests
cd /home/user/fresiaflow/src/FresiaFlow.Tests
dotnet test

# Crear migración
dotnet ef migrations add NombreMigracion \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Aplicar migración
dotnet ef database update \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Build de la solución
dotnet build

# Restaurar paquetes
dotnet restore
```

### Frontend

```bash
# Instalar dependencias
cd /home/user/fresiaflow/apps/fresiaflow-web
npm install

# Servidor de desarrollo
npm start  # http://localhost:4200

# Build de producción
npm run build

# Tests E2E
npm run e2e            # Interactivo
npm run e2e:headless   # Sin interfaz
npm run e2e:electron   # Navegador Electron

# Tests unitarios
npm run test
```

### Docker

```bash
# Iniciar todos los servicios
docker-compose up -d

# Ver logs
docker-compose logs -f
docker-compose logs -f api
docker-compose logs -f web
docker-compose logs -f postgres

# Reconstruir e iniciar
docker-compose up -d --build

# Detener servicios
docker-compose down

# Detener y eliminar volúmenes (BORRA LA BASE DE DATOS)
docker-compose down -v

# Acceder al contenedor
docker-compose exec api sh
docker-compose exec postgres psql -U postgres -d fresiaflow
```

### Git

```bash
# Verificar estado
git status

# Preparar cambios
git add .

# Hacer commit
git commit -m "Mensaje descriptivo"

# Push a rama de funcionalidad
git push -u origin claude/add-claude-documentation-m6l3I

# Fetch de rama específica
git fetch origin claude/add-claude-documentation-m6l3I

# Pull de rama específica
git pull origin claude/add-claude-documentation-m6l3I
```

### Base de Datos

```bash
# Conectar a PostgreSQL (local)
psql -U postgres -d fresiaflow -h localhost -p 5432

# Conectar a PostgreSQL (Docker)
docker-compose exec postgres psql -U postgres -d fresiaflow

# Consultas comunes
SELECT * FROM "InvoiceReceived" LIMIT 10;
SELECT * FROM "AccountingEntry" LIMIT 10;
SELECT * FROM "__EFMigrationsHistory";
```

---

## Sistema de Agentes (Cursor IDE)

FresiaFlow usa un patrón de **Router de Agentes** para desarrollo asistido por IA. Estos agentes son personas especializadas para diferentes tareas de desarrollo.

**Ubicación**: `/home/user/fresiaflow/docs/06-agentes/`

**Agentes Disponibles**:

| Agente | Rol | Cuándo Usar |
|--------|-----|-------------|
| **ARQ** | Arquitecto Hexagonal | Arquitectura, capas, dependencias, estructura |
| **DOM** | Experto en Dominio | Entidades, facturas, impuestos, reglas de negocio |
| **INT** | Ingeniero de Integración | APIs externas, banking, OCR, resiliencia |
| **IA** | Especialista en IA | OpenAI, prompts, PDFs, RAG, extracción |
| **REV** | Revisor de Código | Revisión de código, mejoras, calidad |
| **COG** | Optimizador Cognitivo | Bloqueos mentales, claridad, desglose de pasos |
| **PO** | Product Owner | Prioridades, MVP, valor de negocio |
| **DOC** | Especialista en Documentación | Comentarios XML, docs de arquitectura, docs de API |
| **AYU** | Generador de Ayuda | Guías de usuario, FAQs, contenido de ayuda |
| **TEST** | Experto en Testing | Generación de tests, ejecución, cobertura |

**Activación**: Ver `.cursor/rules.md` y `.cursor/prompts.md`

**Uso**: Al trabajar con Cursor IDE, el router selecciona automáticamente el agente apropiado según la tarea. Cada agente tiene experiencia específica y sigue reglas estrictas para su dominio.

---

## Resumen de Reglas Críticas

1. **NUNCA** romper la arquitectura hexagonal (Domain debe ser puro)
2. **NUNCA** poner lógica de negocio en Controllers o Components
3. **SIEMPRE** usar puertos para dependencias externas
4. **SIEMPRE** validar salidas de IA con reglas deterministas
5. **NUNCA** hacer commit de secretos o credenciales
6. **SIEMPRE** hacer push a la rama correcta con flag `-u`
7. **EVITAR** sobre-ingeniería y abstracciones prematuras
8. **PREFERIR** simplicidad y claridad sobre ingeniosidad
9. **TESTEAR** reglas de negocio en Domain, orquestación en Application
10. **DOCUMENTAR** decisiones no obvias y lógica compleja

---

## Obtener Ayuda

- **Documentación**: `/home/user/fresiaflow/docs/`
- **Guías de Agentes**: `/home/user/fresiaflow/docs/06-agentes/`
- **README**: `/home/user/fresiaflow/README.md`
- **Guía Docker**: `/home/user/fresiaflow/README.Docker.md`
- **API Swagger**: http://localhost:5000/swagger (cuando está ejecutándose)

---

**Versión**: 1.0
**Última Actualización**: 2026-01-22
**Mantenido Por**: Equipo de Desarrollo FresiaFlow

Este documento debe actualizarse cuando:
- Los patrones de arquitectura cambien
- Se añadan nuevas funcionalidades importantes
- Los flujos de trabajo de desarrollo se modifiquen
- Se establezcan nuevas convenciones

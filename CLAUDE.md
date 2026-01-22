# CLAUDE.md - AI Assistant Guide for FresiaFlow

**Last Updated**: 2026-01-22
**Version**: 1.0

This document provides comprehensive guidance for AI assistants working with the FresiaFlow codebase. It covers architecture, conventions, workflows, and key patterns that must be followed.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Codebase Structure](#codebase-structure)
- [Architecture Principles](#architecture-principles)
- [Technology Stack](#technology-stack)
- [Development Workflows](#development-workflows)
- [Testing Conventions](#testing-conventions)
- [Git Conventions](#git-conventions)
- [API Structure](#api-structure)
- [Domain Model](#domain-model)
- [AI Orchestration](#ai-orchestration)
- [Important Conventions](#important-conventions)
- [Anti-Patterns to Avoid](#anti-patterns-to-avoid)
- [File Locations Reference](#file-locations-reference)
- [Quick Command Reference](#quick-command-reference)

---

## Project Overview

**FresiaFlow** is a virtual administrative secretary system for micro-SMEs (micro-pymes), focusing on invoice management, banking reconciliation, and task automation using AI.

**Core Capabilities:**
- Invoice management (PDF upload, OCR extraction, validation)
- Bank transaction synchronization via Open Banking (TrueLayer)
- Bank reconciliation with invoices
- Daily task management
- AI orchestration with OpenAI API (document classification, extraction, chat)
- RAG (Retrieval-Augmented Generation) with internal procedures
- OneDrive synchronization for invoice ingestion
- WhatsApp notifications via Meta API
- Full accounting module with journal entries

**Primary Language**: Spanish (for domain concepts, documentation, and user-facing content)
**Code Language**: English (for code, comments, and technical documentation)

---

## Codebase Structure

```
/home/user/fresiaflow/
├── src/                              # Backend (C# / ASP.NET Core 8.0)
│   ├── FresiaFlow.Domain/            # Pure domain (NO external dependencies)
│   │   ├── Invoices/                 # Invoice aggregates
│   │   ├── InvoicesReceived/         # Received invoices (facturas recibidas)
│   │   ├── Banking/                  # Bank accounts & transactions
│   │   ├── Accounting/               # Accounting entries
│   │   ├── Reconciliation/           # Bank reconciliation
│   │   ├── Tasks/                    # Daily tasks
│   │   └── Shared/                   # Value objects (Money, DateRange)
│   │
│   ├── FresiaFlow.Application/       # Use cases, ports, orchestration
│   │   ├── UseCases/                 # Application use cases
│   │   │   ├── Invoices/
│   │   │   ├── Banking/
│   │   │   ├── Accounting/
│   │   │   ├── Dashboard/
│   │   │   └── Tasks/
│   │   ├── Ports/                    # Port interfaces (outbound & inbound)
│   │   │   ├── Outbound/             # External dependencies (repos, services)
│   │   │   └── Inbound/              # Use case contracts
│   │   └── Services/                 # Application services (AI orchestrator)
│   │
│   ├── FresiaFlow.Adapters/          # Port implementations
│   │   ├── Inbound/                  # API Controllers, DTOs
│   │   │   └── Api/Controllers/
│   │   └── Outbound/                 # Repository, OpenAI, Banking, etc.
│   │       ├── Persistence/          # EF Core + PostgreSQL
│   │       ├── OpenAI/               # Invoice extraction, chat
│   │       ├── Storage/              # File system
│   │       ├── Banking/              # TrueLayer integration
│   │       ├── Pdf/                  # PdfPig text extraction
│   │       ├── Excel/                # Import/export
│   │       ├── OneDrive/             # Sync service
│   │       ├── WhatsApp/             # Meta API
│   │       └── Rag/                  # Vector store
│   │
│   ├── FresiaFlow.Infrastructure/    # DI configuration
│   │   └── DependencyInjection.cs    # Central DI wiring
│   │
│   ├── FresiaFlow.Api/               # ASP.NET Core entry point
│   │   ├── Program.cs
│   │   ├── appsettings.json          # Configuration
│   │   └── appsettings.Development.json
│   │
│   └── FresiaFlow.Tests/             # Unit & integration tests
│       ├── Domain/
│       ├── Application/
│       └── Adapters/
│
├── apps/                             # Frontend applications
│   ├── fresiaflow-web/               # Angular 17 web app
│   │   ├── domain/                   # Domain models (TypeScript)
│   │   ├── ports/                    # Port interfaces
│   │   ├── application/              # Facades
│   │   ├── infrastructure/           # HTTP adapters, services
│   │   │   └── api/                  # API implementations
│   │   └── ui/                       # Angular components
│   │       ├── components/
│   │       ├── pages/
│   │       └── layout/
│   │
│   └── fresiaflow-mobile/            # Ionic + Angular (scaffolding)
│
├── docs/                             # Comprehensive documentation
│   ├── 01-usuarios/                  # End-user guides
│   ├── 02-setup/                     # Installation & configuration
│   ├── 03-api/                       # API documentation
│   ├── 04-funcionalidades/           # Feature modules
│   ├── 05-desarrollo/                # Developer guides
│   └── 06-agentes/                   # AI agent documentation
│       ├── ARQ.md                    # Hexagonal Architect
│       ├── DOM.md                    # Domain Expert
│       ├── INT.md                    # Integration Engineer
│       ├── IA.md                     # AI Specialist
│       ├── REV.md                    # Code Reviewer
│       ├── COG.md                    # Cognitive Optimizer
│       ├── PO.md                     # Product Owner
│       ├── DOC.md                    # Documentation Specialist
│       └── AYU.md                    # User Help Generator
│
├── .cursor/                          # Cursor IDE configuration
│   ├── rules.md                      # Agent routing rules
│   └── prompts.md                    # Agent prompt templates
│
├── docker-compose.yml                # Multi-container orchestration
├── README.md                         # Project overview (Spanish)
├── README.Docker.md                  # Docker setup guide
└── FresiaFlow.sln                    # Visual Studio solution
```

---

## Architecture Principles

FresiaFlow follows **strict Hexagonal Architecture (Ports & Adapters)**. These principles are NON-NEGOTIABLE:

### 1. Pure Domain Layer

**CRITICAL RULE**: The Domain layer has ZERO external dependencies.

- ❌ NO Entity Framework
- ❌ NO HTTP/ASP.NET
- ❌ NO OpenAI
- ❌ NO database libraries
- ❌ NO external NuGet packages (except primitives)
- ✅ ONLY plain C# classes, value objects, and business rules

**Why**: Ensures business logic is testable, maintainable, and independent of infrastructure changes.

**File**: `/home/user/fresiaflow/src/FresiaFlow.Domain/`

### 2. Port & Adapter Pattern

**Outbound Ports** (Application → Infrastructure):
- Defined as interfaces in `FresiaFlow.Application/Ports/Outbound/`
- Implemented in `FresiaFlow.Adapters/Outbound/`
- Examples: `IInvoiceRepository`, `IOpenAIClient`, `IBankProvider`, `IFileStorage`

**Inbound Ports** (Infrastructure → Application):
- Defined as interfaces in `FresiaFlow.Application/Ports/Inbound/`
- Use case contracts (e.g., `IUploadInvoiceUseCase`)
- Implemented by use cases in `FresiaFlow.Application/UseCases/`

**Adapters**:
- Inbound: Controllers in `FresiaFlow.Adapters/Inbound/Api/Controllers/`
- Outbound: Implementations in `FresiaFlow.Adapters/Outbound/`

### 3. Dependency Flow

```
FresiaFlow.Domain         ← NO imports from other layers
    ↑
FresiaFlow.Application    ← Imports Domain only
    ↑
FresiaFlow.Adapters       ← Imports Application, implements ports
FresiaFlow.Infrastructure ← Wires everything together
    ↑
FresiaFlow.Api            ← Entry point (Program.cs)
```

### 4. Frontend Hexagonal Structure (Adapted)

Angular frontend follows adapted hexagonal pattern:

```
domain/         → Data models (Invoice, Task, Dashboard)
ports/          → Port interfaces (InvoiceApiPort, TaskApiPort)
application/    → Facades (InvoiceFacade, TaskFacade) - orchestration
infrastructure/ → HTTP adapters, services (implements ports)
ui/             → Components, pages, layout (presentation)
```

### 5. No Business Logic in Controllers or Components

**Backend**: Controllers ONLY delegate to use cases. No business logic.
**Frontend**: Components ONLY call facades. No business logic.

### 6. AI as Orchestrator, Not Decision Maker

**CRITICAL**: AI does NOT make business decisions or enforce accounting rules.

- AI extracts data from documents (OCR, classification)
- AI assists with natural language queries
- Business rules are DETERMINISTIC and live in Domain/Application
- Validation happens AFTER AI extraction using domain rules

---

## Technology Stack

### Backend

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 8.0 | Backend framework |
| ASP.NET Core | 8.0 | Web API |
| Entity Framework Core | 8.0 | ORM |
| PostgreSQL | 16 | Database |
| Npgsql | Latest | PostgreSQL provider |
| OpenAI API | Latest | LLM for extraction & chat |
| PdfPig | Latest | PDF text extraction |
| ClosedXML / EPPlus | Latest | Excel import/export |
| SignalR | 8.0 | Real-time WebSocket |
| xUnit / NUnit | Latest | Testing framework |

**Key NuGet Packages**:
- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Microsoft.EntityFrameworkCore.Design`
- `OpenAI` (official SDK)
- `PdfPig`
- `ClosedXML`
- `Microsoft.AspNetCore.SignalR`

### Frontend

| Technology | Version | Purpose |
|------------|---------|---------|
| Angular | 17.0 | Frontend framework |
| TypeScript | 5.2 | Typed JavaScript |
| RxJS | 7.8 | Reactive programming |
| PrimeNG | 17.18 | UI component library |
| PrimeIcons | Latest | Icon library |
| Cypress | 15.8 | E2E testing |

**Frontend Commands**:
```bash
cd apps/fresiaflow-web
npm install
npm start              # ng serve with proxy
npm run build          # Production build
npm run e2e            # Cypress E2E tests
npm run e2e:headless   # Headless Cypress
```

### Infrastructure

- **Database**: PostgreSQL 16 Alpine (Docker)
- **Web Server**: nginx (for Angular in Docker)
- **Containerization**: Docker + Docker Compose
- **Version Control**: Git

### External Services

- **OpenAI API**: GPT-4o, GPT-4o-mini
- **TrueLayer**: Open Banking AIS (Account Information Services)
- **Meta WhatsApp API**: Notifications
- **OneDrive API**: File synchronization

---

## Development Workflows

### Backend Development

**1. Database Migrations**

```bash
# Create migration
cd /home/user/fresiaflow
dotnet ef migrations add MigrationName \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Apply migration
dotnet ef database update \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Rollback migration
dotnet ef database update PreviousMigrationName \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api
```

**IMPORTANT**: Migrations are auto-applied on API startup in `Program.cs`.

**2. Running Backend**

```bash
cd /home/user/fresiaflow/src/FresiaFlow.Api
dotnet run
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
```

**3. Running Tests**

```bash
cd /home/user/fresiaflow/src/FresiaFlow.Tests
dotnet test
```

### Frontend Development

**1. Development Server**

```bash
cd /home/user/fresiaflow/apps/fresiaflow-web
npm install
npm start  # Uses proxy.conf.json to proxy /api/* to localhost:5000
# Frontend: http://localhost:4200
```

**2. Building**

```bash
npm run build  # Production build → dist/fresiaflow-web
```

**3. E2E Tests**

```bash
npm run e2e            # Opens Cypress UI
npm run e2e:headless   # Runs tests headlessly
```

**Test Files**: `/home/user/fresiaflow/apps/fresiaflow-web/cypress/e2e/`

### Docker Workflow

**Start all services**:
```bash
cd /home/user/fresiaflow
docker-compose up -d
```

**Access**:
- Frontend: http://localhost:4200
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- PostgreSQL: localhost:5432 (user: postgres, password: Fresia_31)

**Rebuild**:
```bash
docker-compose up -d --build
```

**Logs**:
```bash
docker-compose logs -f api
docker-compose logs -f web
docker-compose logs -f postgres
```

**Stop**:
```bash
docker-compose down        # Keep volumes
docker-compose down -v     # Remove volumes (DELETE DATABASE)
```

---

## Testing Conventions

### Backend Testing

**Location**: `/home/user/fresiaflow/src/FresiaFlow.Tests/`

**Structure**:
```
FresiaFlow.Tests/
├── Domain/              # Domain entity tests
│   ├── InvoiceTests.cs
│   ├── InvoiceRulesTests.cs
│   └── MoneyTests.cs
├── Application/         # Use case tests
│   ├── UploadInvoiceUseCaseTests.cs
│   └── DashboardUseCaseTests.cs
└── Adapters/            # Adapter tests
    ├── TasksControllerTests.cs
    └── SignalRSyncProgressNotifierTests.cs
```

**Patterns**:
- Use **AAA pattern**: Arrange, Act, Assert
- Mock external dependencies (repositories, services)
- Test business rules in Domain tests
- Test orchestration in Application tests
- Test HTTP behavior in Adapter tests

**Framework**: xUnit or NUnit (check existing test files)

### Frontend Testing

**Location**: `/home/user/fresiaflow/apps/fresiaflow-web/cypress/e2e/`

**E2E Test Files**:
- `navigation.cy.ts` - Page navigation
- `invoices.cy.ts` - Invoice management
- `dashboard.cy.ts` - Dashboard rendering
- `accounting.cy.ts` - Accounting operations
- `accounting-complete.cy.ts` - Full accounting workflows
- `banking.cy.ts` - Banking features
- `tasks.cy.ts` - Task management
- `settings.cy.ts` - Settings

**Run Tests**:
```bash
npm run e2e            # Interactive Cypress UI
npm run e2e:headless   # Headless mode
npm run e2e:electron   # Electron browser
```

---

## Git Conventions

### Branch Strategy

**Current Branch**: `claude/add-claude-documentation-m6l3I`

**Branch Naming**:
- Feature branches: `claude/<descriptive-name>-<session-id>`
- Must start with `claude/` and end with session ID for push permissions

### Commit Messages

**Style**: Clear, descriptive, action-oriented

**Examples from History**:
```
✅ Update architectural review agent documentation
✅ Actualizar .gitignore para excluir .angular/
✅ Resolver conflicto de merge y excluir videos de Cypress del repositorio
✅ Update Docker configuration and Angular build settings: remove version from docker-compose.yml, adjust budget limits in angular.json, and enhance Dockerfile to handle Angular 17 output directory changes for improved deployment.
✅ Add Docker support for FresiaFlow: include Dockerfile and docker-compose.yml for API, web, and PostgreSQL services. Create .dockerignore files for both API and Angular frontend. Update README.Docker.md with setup instructions and service details.
```

**Conventions**:
- English or Spanish (both acceptable)
- Present tense ("Add feature" not "Added feature")
- Descriptive and concise
- Breaking changes mentioned explicitly
- Reference related components

### .gitignore

**Ignored**:
- .NET: `bin/`, `obj/`, `*.dll`, `*.exe`, `*.pdb`
- Node: `node_modules/`, `dist/`, `.angular/`
- IDEs: `.vscode/`, `.idea/`, `*.swp`
- Environment: `.env`, `appsettings.*.json` (except example files)
- Uploads: `uploads/`, `incoming-invoices/`, `processed/`, `*.pdf`
- Cypress: `cypress/videos/`, `cypress/screenshots/`

### Push Requirements

**CRITICAL**: Push with `-u` flag and correct branch name:

```bash
git push -u origin claude/add-claude-documentation-m6l3I
```

**If push fails (network errors)**: Retry up to 4 times with exponential backoff (2s, 4s, 8s, 16s).

**For fetch/pull**: Fetch specific branches when possible:
```bash
git fetch origin claude/add-claude-documentation-m6l3I
git pull origin claude/add-claude-documentation-m6l3I
```

---

## API Structure

### Controllers

**Location**: `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/`

**Key Controllers**:

1. **InvoicesController** (`/api/invoices`)
   - `GET /api/invoices` - List all (filters: year, quarter, supplier, paymentType)
   - `GET /api/invoices/{id}` - Get by ID
   - `POST /api/invoices/upload` - Upload PDF
   - `PUT /api/invoices/{id}` - Update invoice
   - `PATCH /api/invoices/{id}/supplier` - Update supplier
   - `DELETE /api/invoices/{id}` - Delete
   - `GET /api/invoices/{id}/download` - Download original file
   - `GET /api/invoices/export` - Export to Excel
   - `POST /api/invoices/chat` - Chat about invoices

2. **AccountingController** (`/api/accounting`)
   - `GET /api/accounting/entries` - Get entries
   - `POST /api/accounting/entries` - Create entry
   - `PUT /api/accounting/entries/{id}` - Update
   - `POST /api/accounting/generate` - Generate from invoices

3. **BankingController** (`/api/banking`)
   - Sync bank transactions

4. **TasksController** (`/api/tasks`)
   - CRUD for daily tasks

5. **DashboardController** (`/api/dashboard`)
   - Dashboard metrics

6. **ChatController** (`/api/chat`)
   - AI chat orchestration

7. **OneDriveSyncController** (`/api/onedrive`)
   - OneDrive synchronization

8. **SettingsController** (`/api/settings`)
   - System settings

### SignalR Hub

**Hub**: `SyncProgressHub`
**Purpose**: Real-time progress notifications for:
- OCR processing
- OneDrive sync
- Accounting generation
- Long-running operations

**Usage**: Frontend subscribes to progress events.

### DTOs

**Location**: `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Dtos/`

**Pattern**: Separate request/response DTOs from domain entities.

---

## Domain Model

### Core Entities

**Location**: `/home/user/fresiaflow/src/FresiaFlow.Domain/`

#### 1. InvoiceReceived (Facturas Recibidas)

**File**: `InvoicesReceived/InvoiceReceived.cs`

**Key Properties**:
- `Id` (Guid)
- `InvoiceNumber` (string)
- `IssueDate` (DateTime)
- `ReceivedDate` (DateTime)
- `SupplierName`, `SupplierTaxId`, `SupplierAddress`
- `SubtotalAmount`, `TaxAmount`, `IrpfAmount`, `TotalAmount` (Money)
- `PaymentType` (enum: Bank/Cash)
- `Payments` (collection)
- `Lines` (collection of InvoiceReceivedLine)
- `Origin`, `OriginalFilePath`, `ProcessedFilePath`
- `ExtractionConfidence` (double)

**Business Rules**:
- All invoices are accounted from receipt (no "pending" status)
- IRPF (tax withholding) handling for professional services
- IVA (VAT) validation
- Temporal integrity (IssueDate ≤ ReceivedDate)

#### 2. AccountingEntry

**File**: `Accounting/AccountingEntry.cs`

**Purpose**: Journal entries with line items linked to invoices.

**Key Properties**:
- `Id`, `EntryNumber`, `EntryDate`
- `Description`
- `Lines` (collection of AccountingEntryLine with Debit/Credit)
- `InvoiceReceivedId` (optional reference)

#### 3. BankTransaction

**File**: `Banking/BankTransaction.cs`

**Purpose**: Transactions from Open Banking APIs for reconciliation.

**Key Properties**:
- `Id`, `TransactionId` (external)
- `BankAccountId`
- `Date`, `Amount`, `Description`
- `Merchant`, `Category`

#### 4. Task

**File**: `Tasks/Task.cs`

**Purpose**: Daily task management.

**Key Properties**:
- `Id`, `Title`, `Description`
- `Status` (enum: Pending/InProgress/Completed)
- `Priority`, `DueDate`

#### 5. Money (Value Object)

**File**: `Shared/Money.cs`

**Purpose**: Encapsulate currency and amount.

**Features**:
- Decimal value + currency code
- Operator overloads (addition, subtraction)
- Immutable after creation

### Accounting Model

**CRITICAL PRINCIPLE**: All invoices are accounted from receipt.

- NO "pending" or "in process" status
- Invoices enter the system as already contabilizadas
- IRPF handling for tax withholding
- IVA (VAT) breakdown by line item

**Spanish Tax Concepts**:
- **IRPF**: Impuesto sobre la Renta de las Personas Físicas (income tax withholding)
- **IVA**: Impuesto sobre el Valor Añadido (VAT)
- **CIF/NIF**: Tax identification numbers (Código de Identificación Fiscal / Número de Identificación Fiscal)

---

## AI Orchestration

### OpenAI Pipeline

**Location**: `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/OpenAI/`

**Multi-Stage Pipeline**:

1. **OCR Base** (PdfPig)
   - Extract text + layout (bounding boxes)
   - Cache in `InvoiceProcessingSnapshot` table
   - Reuse for multiple extraction attempts

2. **Document Classification** (Lightweight Model)
   - Model: `gpt-4o-mini`
   - Identifies: document type, language, supplier
   - Fast and cheap

3. **Invoice Extraction** (Full IA)
   - Model: `gpt-4o-mini` (fallback: `gpt-4o`)
   - Sophisticated prompts in `appsettings.json` (>1000 lines)
   - Spanish-specific:
     - CIF/NIF normalization
     - IRPF handling
     - Date format conversion (DD/MM/YYYY)
     - IVA breakdown

4. **Validation** (Deterministic)
   - Business rules validate totals
   - Check IVA calculations
   - Temporal integrity
   - If confidence < threshold → retry with expensive model

5. **Human Audit**
   - Low confidence invoices flagged for review

### AI Orchestrator

**Class**: `FresiaFlowOrchestrator`
**Location**: `FresiaFlow.Application/Services/`

**Responsibilities**:
- Route user queries to appropriate tools
- Call OpenAI API with structured outputs
- Manage conversation context
- Invoke domain use cases via tool calling

**Router**: `FresiaFlowRouter` - Determines which agent/tool to use.

**Tool Registry**: `ToolRegistry` - Maps tool names to use cases.

### Prompts

**Location**: `appsettings.json` → `OpenAi:InvoiceExtractionPrompt`

**Key Prompt Features**:
- Detailed Spanish language instructions
- IRPF extraction logic
- IVA line-by-line breakdown
- Supplier identification with CIF/NIF
- Date conversion from Spanish format
- Confidence scoring

### RAG (Retrieval-Augmented Generation)

**Purpose**: Retrieve internal procedures/documents to augment AI responses.

**Implementation**: Vector store adapter in `Adapters/Outbound/Rag/`

---

## Important Conventions

### 1. Namespace Conventions

**Root Namespace**: `FresiaFlow`

**Structure**:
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

### 2. Naming Conventions

**Backend (C#)**:
- PascalCase for classes, methods, properties
- camelCase for parameters, local variables
- Interfaces start with `I` (e.g., `IInvoiceRepository`)
- Use cases end with `UseCase` (e.g., `UploadInvoiceUseCase`)
- Ports clearly named (e.g., `IOpenAIClient`, `IBankProvider`)

**Frontend (TypeScript/Angular)**:
- PascalCase for classes, interfaces, types
- camelCase for methods, properties, variables
- Kebab-case for file names (e.g., `invoice-list.component.ts`)
- Facades end with `Facade` (e.g., `InvoiceFacade`)
- Ports end with `Port` (e.g., `InvoiceApiPort`)

### 3. File Organization

**Backend**:
- One class per file
- File name matches class name
- Related classes in same subdirectory

**Frontend**:
- Component = `.component.ts` + `.component.html` + `.component.css`
- Services = `.service.ts`
- Models = `.model.ts` (in `domain/`)

### 4. Configuration

**appsettings.json** structure:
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

**IMPORTANT**: Never commit secrets to git. Use `appsettings.Development.json` (gitignored) for local secrets.

### 5. Error Handling

**Backend**:
- Use exceptions for exceptional cases
- Return results/DTOs for expected outcomes
- Log errors with context
- Return appropriate HTTP status codes (400, 404, 500)

**Frontend**:
- Use RxJS operators for error handling (`catchError`)
- Display user-friendly messages
- Log errors to console in development

### 6. Logging

**Backend**: Use `ILogger<T>` from Microsoft.Extensions.Logging

```csharp
private readonly ILogger<InvoicesController> _logger;

_logger.LogInformation("Uploading invoice {FileName}", fileName);
_logger.LogError(ex, "Error uploading invoice {FileName}", fileName);
```

**Frontend**: Use `console.log`, `console.warn`, `console.error`

### 7. Dependency Injection

**Backend**: All dependencies injected via constructor in `DependencyInjection.cs`

**Registration Pattern**:
```csharp
// Repositories (Scoped)
services.AddScoped<IInvoiceRepository, InvoiceRepository>();

// Services (Scoped)
services.AddScoped<IUploadInvoiceUseCase, UploadInvoiceUseCase>();

// Hosted Services (Singleton)
services.AddHostedService<FileSystemInvoiceWatcherService>();

// HttpClient factories
services.AddHttpClient<IOpenAIClient, OpenAIClient>();
```

**Frontend**: Use Angular dependency injection (`@Injectable()`)

---

## Anti-Patterns to Avoid

### 1. Breaking Hexagonal Architecture

❌ **DON'T**:
- Import EF Core in Domain
- Put business logic in Controllers
- Reference infrastructure from Domain
- Create circular dependencies

✅ **DO**:
- Keep Domain pure
- Use ports for external dependencies
- Delegate to use cases from Controllers

### 2. Over-Engineering

❌ **DON'T**:
- Create abstractions for single-use code
- Add features not requested
- Design for hypothetical future requirements
- Create helpers/utilities for one-time operations

✅ **DO**:
- Keep it simple
- Add complexity only when needed
- Refactor when patterns emerge (not before)

### 3. AI Deciding Business Rules

❌ **DON'T**:
- Let OpenAI determine accounting rules
- Trust AI output without validation
- Use AI for calculations or critical decisions

✅ **DO**:
- Use AI for extraction and classification
- Validate AI output with deterministic rules
- Keep business logic in Domain/Application

### 4. Implicit Magic

❌ **DON'T**:
- Use reflection for critical paths
- Create "magic" automations without traceability
- Hide important logic in attributes/decorators

✅ **DO**:
- Prefer explicit code
- Make flows traceable
- Document non-obvious behavior

### 5. Poor Commit Hygiene

❌ **DON'T**:
- Commit secrets or credentials
- Push to wrong branch
- Use vague commit messages ("fix", "update")
- Commit generated files (bin/, dist/, node_modules/)

✅ **DO**:
- Use descriptive commit messages
- Verify branch before pushing
- Review .gitignore regularly
- Keep commits focused and atomic

---

## File Locations Reference

### Backend Core Files

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/FresiaFlow.sln` | Visual Studio solution |
| `/home/user/fresiaflow/src/FresiaFlow.Api/Program.cs` | Entry point |
| `/home/user/fresiaflow/src/FresiaFlow.Api/appsettings.json` | Configuration |
| `/home/user/fresiaflow/src/FresiaFlow.Infrastructure/DependencyInjection.cs` | DI wiring |

### Domain Entities

| Path | Entity |
|------|--------|
| `/home/user/fresiaflow/src/FresiaFlow.Domain/InvoicesReceived/InvoiceReceived.cs` | Invoice model |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Accounting/AccountingEntry.cs` | Accounting entry |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Banking/BankTransaction.cs` | Bank transaction |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Tasks/Task.cs` | Task model |
| `/home/user/fresiaflow/src/FresiaFlow.Domain/Shared/Money.cs` | Money value object |

### Use Cases

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Invoices/` | Invoice use cases |
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Accounting/` | Accounting use cases |
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Banking/` | Banking use cases |
| `/home/user/fresiaflow/src/FresiaFlow.Application/UseCases/Tasks/` | Task use cases |

### Controllers

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/InvoicesController.cs` | Invoice API |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/AccountingController.cs` | Accounting API |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/BankingController.cs` | Banking API |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Inbound/Api/Controllers/TasksController.cs` | Tasks API |

### Database

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/Persistence/FresiaFlowDbContext.cs` | EF Core DbContext |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/Persistence/Migrations/` | Database migrations |
| `/home/user/fresiaflow/src/FresiaFlow.Adapters/Outbound/Persistence/Repositories/` | Repository implementations |

### Frontend

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/apps/fresiaflow-web/domain/` | TypeScript models |
| `/home/user/fresiaflow/apps/fresiaflow-web/ports/` | Port interfaces |
| `/home/user/fresiaflow/apps/fresiaflow-web/application/` | Facades |
| `/home/user/fresiaflow/apps/fresiaflow-web/infrastructure/api/` | HTTP adapters |
| `/home/user/fresiaflow/apps/fresiaflow-web/ui/` | Angular components |

### Tests

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/src/FresiaFlow.Tests/Domain/` | Domain tests |
| `/home/user/fresiaflow/src/FresiaFlow.Tests/Application/` | Use case tests |
| `/home/user/fresiaflow/src/FresiaFlow.Tests/Adapters/` | Adapter tests |
| `/home/user/fresiaflow/apps/fresiaflow-web/cypress/e2e/` | E2E tests |

### Documentation

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/docs/01-usuarios/` | User guides |
| `/home/user/fresiaflow/docs/02-setup/` | Setup guides |
| `/home/user/fresiaflow/docs/03-api/` | API documentation |
| `/home/user/fresiaflow/docs/04-funcionalidades/` | Feature documentation |
| `/home/user/fresiaflow/docs/05-desarrollo/` | Developer guides |
| `/home/user/fresiaflow/docs/06-agentes/` | AI agent documentation |

### Configuration

| Path | Purpose |
|------|---------|
| `/home/user/fresiaflow/.cursor/rules.md` | Agent routing rules |
| `/home/user/fresiaflow/.cursor/prompts.md` | Agent prompts |
| `/home/user/fresiaflow/docker-compose.yml` | Docker orchestration |
| `/home/user/fresiaflow/apps/fresiaflow-web/proxy.conf.json` | Frontend proxy config |
| `/home/user/fresiaflow/apps/fresiaflow-web/angular.json` | Angular configuration |

---

## Quick Command Reference

### Backend

```bash
# Run API
cd /home/user/fresiaflow/src/FresiaFlow.Api
dotnet run

# Run tests
cd /home/user/fresiaflow/src/FresiaFlow.Tests
dotnet test

# Create migration
dotnet ef migrations add MigrationName \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Apply migration
dotnet ef database update \
  --project src/FresiaFlow.Adapters \
  --startup-project src/FresiaFlow.Api

# Build solution
dotnet build

# Restore packages
dotnet restore
```

### Frontend

```bash
# Install dependencies
cd /home/user/fresiaflow/apps/fresiaflow-web
npm install

# Development server
npm start  # http://localhost:4200

# Production build
npm run build

# E2E tests
npm run e2e            # Interactive
npm run e2e:headless   # Headless
npm run e2e:electron   # Electron browser

# Unit tests
npm run test
```

### Docker

```bash
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f
docker-compose logs -f api
docker-compose logs -f web
docker-compose logs -f postgres

# Rebuild and start
docker-compose up -d --build

# Stop services
docker-compose down

# Stop and remove volumes (DELETE DATABASE)
docker-compose down -v

# Access container
docker-compose exec api sh
docker-compose exec postgres psql -U postgres -d fresiaflow
```

### Git

```bash
# Check status
git status

# Stage changes
git add .

# Commit
git commit -m "Descriptive message"

# Push to feature branch
git push -u origin claude/add-claude-documentation-m6l3I

# Fetch specific branch
git fetch origin claude/add-claude-documentation-m6l3I

# Pull specific branch
git pull origin claude/add-claude-documentation-m6l3I
```

### Database

```bash
# Connect to PostgreSQL (local)
psql -U postgres -d fresiaflow -h localhost -p 5432

# Connect to PostgreSQL (Docker)
docker-compose exec postgres psql -U postgres -d fresiaflow

# Common queries
SELECT * FROM "InvoiceReceived" LIMIT 10;
SELECT * FROM "AccountingEntry" LIMIT 10;
SELECT * FROM "__EFMigrationsHistory";
```

---

## Agent System (Cursor IDE)

FresiaFlow uses a **Router of Agents** pattern for AI-assisted development. These agents are specialized personas for different development tasks.

**Location**: `/home/user/fresiaflow/docs/06-agentes/`

**Available Agents**:

| Agent | Role | When to Use |
|-------|------|-------------|
| **ARQ** | Hexagonal Architect | Architecture, layers, dependencies, structure |
| **DOM** | Domain Expert | Entities, invoices, taxes, business rules |
| **INT** | Integration Engineer | External APIs, banking, OCR, resilience |
| **IA** | AI Specialist | OpenAI, prompts, PDFs, RAG, extraction |
| **REV** | Code Reviewer | Code review, improvements, quality |
| **COG** | Cognitive Optimizer | Mental blocks, clarity, step breakdown |
| **PO** | Product Owner | Priorities, MVP, business value |
| **DOC** | Documentation Specialist | XML comments, architecture docs, API docs |
| **AYU** | User Help Generator | User guides, FAQs, help content |
| **TEST** | Testing Expert | Test generation, execution, coverage |

**Activation**: See `.cursor/rules.md` and `.cursor/prompts.md`

**Usage**: When working with Cursor IDE, the router automatically selects the appropriate agent based on the task. Each agent has specific expertise and follows strict rules for their domain.

---

## Summary of Critical Rules

1. **NEVER** break hexagonal architecture (Domain must be pure)
2. **NEVER** put business logic in Controllers or Components
3. **ALWAYS** use ports for external dependencies
4. **ALWAYS** validate AI output with deterministic rules
5. **NEVER** commit secrets or credentials
6. **ALWAYS** push to correct branch with `-u` flag
7. **AVOID** over-engineering and premature abstractions
8. **PREFER** simplicity and clarity over cleverness
9. **TEST** business rules in Domain, orchestration in Application
10. **DOCUMENT** non-obvious decisions and complex logic

---

## Getting Help

- **Documentation**: `/home/user/fresiaflow/docs/`
- **Agent Guides**: `/home/user/fresiaflow/docs/06-agentes/`
- **README**: `/home/user/fresiaflow/README.md`
- **Docker Guide**: `/home/user/fresiaflow/README.Docker.md`
- **Swagger API**: http://localhost:5000/swagger (when running)

---

**Version**: 1.0
**Last Updated**: 2026-01-22
**Maintained By**: FresiaFlow Development Team

This document should be updated whenever:
- Architecture patterns change
- New major features are added
- Development workflows are modified
- New conventions are established

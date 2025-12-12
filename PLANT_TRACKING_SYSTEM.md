# Plant Tracking & Compliance System - Vibe Code Architecture

## Executive Summary

A comprehensive full-stack solution for legal cannabis cultivation tracking, compliance documentation, and A/B testing of growing conditions. The system is specifically designed for the **Michigan market**, ensuring compliance with the **Cannabis Regulatory Agency (CRA)** and integration readiness for **Metrc**. It combines RFID/QR code tagging (MasterTag integration), real-time IoT sensor monitoring (Azure-based), and a dual-tier software offering.

---

## 1. System Overview

### 1.1 Core Objectives

**Compliance & Documentation (Michigan CRA)**
- Track complete plant lifecycle from seed to final sale
- Maintain immutable records for legal compliance (Metrc alignment)
- Document seed-to-harvest journey with timestamps and conditions
- Track derived products using multi-part tag system (Flower, Trim, Waste)
- Generate compliance reports for state inspections

**A/B Testing & Optimization**
- Monitor lighting conditions, spectrum, and duration
- Track nutrient supplement timing and dosage
- Monitor air makeup (CO2, airflow)
- Log humidity and temperature variations
- Correlate growing conditions with yield and quality metrics

### 1.2 Market Tiers

| Feature | Premium (RFID) | Basic (Manual Scan) |
|---------|---|---|
| Real-time monitoring | Yes | No |
| Automated tag reading | Yes | Manual QR/RFID scan |
| Environmental sensors | Full suite | Manual data entry |
| A/B testing automation | Advanced | Manual grouping |
| Price point | $$$ | $ |
| Target users | Large operations | Small/medium growers |

---

## 2. Hardware & IoT Architecture

### 2.1 Tag System (MasterTag Integration)

**Plant Tags (3-Part Perforated Stake)**
```
Physical Specifications:
- Form Factor: Pot stake with hole punch (for tying to dried plant)
- Design: 3-part perforated breakaway tag
  1. Main Stake (Plant ID): Stays with root ball/waste
  2. Flower Tag (Part A): Attaches to dried flower batch
  3. Trim Tag (Part B): Attaches to trim/biomass batch

Encoding:
- Hybrid RFID/QR code
- 12-digit Plant ID encoding
```

**Derived Product Workflow**
```
Harvest Split:
1. Flower (Retail/Processor) -> Tag Part A
2. Trim/Leaf (Processor) -> Tag Part B
3. Stems/Stalks (Waste) -> Main Stake (Discarded/Composted)

Tracking:
- Single scan at harvest associates all 3 parts
- Waste disposal recorded for compliance
```

### 2.2 IoT Sensor Network

**Environmental Monitoring Suite**
```
Per Grow Room/Zone:
- Temperature sensors (±0.5°C accuracy)
- Humidity sensors (±2% RH accuracy)
- CO2 monitor (±50 ppm accuracy)
- Light intensity meter (PAR/PPFD)
- Air circulation fan speed monitor
- Soil moisture probes (optional, per plant or zone)

Data Collection:
- Premium: Continuous sampling (every 60 seconds)
- Basic: Manual spot checks (daily entry)

Transmission:
- Premium: MQTT or LoRaWAN to central hub
- Hub aggregates data to cloud
- Fallback to local SQLite on network loss
```

**Plant-Level Sensors (Premium)**
```
Optional per-plant monitoring:
- Individual soil moisture (TDR probes)
- Photosynthesis indicators (optional fluorescence)
- Bio-acoustic data (stress detection)
- Camera-based growth tracking
```

---

## 3. Data Model & Database Schema

### 3.1 Core Entities

```sql
-- Plants (main tracking)
Table: Plants
  - PlantID (PK, UUID)
  - PlantNumber (sequential per batch)
  - BatchID (FK to Batches)
  - GrowRoomID (FK to GrowRooms)
  - GrowZoneID (FK to GrowZones)
  - RFIDTag (unique)
  - QRCode (unique, generates from PlantID)
  - SeedDate (timestamp)
  - GerminatedDate (timestamp, null until germination)
  - TransplantedDate (timestamp)
  - FloweringStartDate (timestamp)
  - HarvestDate (timestamp, null while growing)
  - Status (enum: Seed, Germinating, Vegetative, Flowering, Harvested, Discarded)
  - MotherPlantID (FK, nullable, for clones)
  - CreatedAt (audit)
  - UpdatedAt (audit)

-- Batches (A/B test groups)
Table: Batches
  - BatchID (PK, UUID)
  - BatchNumber (sequential)
  - TestProtocol (FK to TestProtocols)
  - StartDate
  - TargetHarvestDate
  - Status (enum: Planning, Active, Harvested, Completed)
  - Notes
  
-- GrowRooms & GrowZones
Table: GrowRooms
  - GrowRoomID (PK, UUID)
  - Name
  - Capacity
  - Location
  - FacilityID (FK)

Table: GrowZones
  - GrowZoneID (PK, UUID)
  - GrowRoomID (FK)
  - ZoneName
  - RackPosition (optional)
  
-- Environmental Data
Table: EnvironmentalReadings
  - ReadingID (PK, UUID)
  - GrowZoneID (FK)
  - Timestamp (with timezone)
  - Temperature (°C)
  - Humidity (%)
  - CO2Level (ppm)
  - LightIntensity (μmol/m²/s)
  - AirflowSpeed (optional, CFM or percentage)
  - SoilMoisture (optional, %)
  - DataSource (enum: Sensor, ManualEntry, Camera)
  - Accuracy (confidence indicator)

-- Nutrients & Treatments
Table: Treatments
  - TreatmentID (PK, UUID)
  - PlantID (FK)
  - BatchID (FK)
  - TreatmentDate
  - Type (enum: Nutrient, Pesticide, Growth_Regulator, Foliar_Spray, etc.)
  - Product (string, reference to product catalog)
  - Dosage (quantity + unit)
  - ApplicationMethod (enum: Root, Foliar, Media, etc.)
  - Notes
  - TreatedBy (user reference)

-- Test Protocols (A/B test definitions)
Table: TestProtocols
  - ProtocolID (PK, UUID)
  - ProtocolName
  - Description
  - LightingCondition (JSON: spectrum, hours/day, intensity)
  - TemperatureSetpoint (min/max range)
  - HumiditySetpoint (min/max range)
  - CO2Target (ppm)
  - NutrientProfile (reference to formula)
  - AirMakeupStrategy (description)
  - Version (semver)
  - CreatedDate
  - ResearchNotes

-- Harvest Records
Table: HarvestRecords
  - HarvestID (PK, UUID)
  - PlantID (FK)
  - HarvestDate
  - WetWeight (grams)
  - DryWeight (grams)
  - YieldPercentage (dry/wet ratio)
  - Quality (grading: A, B, C, Discard)
  - Notes

-- Derived Products
Table: DerivedProducts
  - DerivedProductID (PK, UUID)
  - SourcePlantID (FK to Plants)
  - ProductType (enum: Clone, Trimming, DriedFlower, PreRoll, Edible, Extract, Other)
  - CreatedDate
  - Weight (grams)
  - RFIDTag (new tag for this product)
  - QRCode (new QR for this product)
  - ProcessingNotes
  - DestinationBatch (FK, optional)
  
-- Compliance Records
Table: ComplianceRecords
  - RecordID (PK, UUID)
  - PlantID (FK, nullable - can be batch-level)
  - RecordType (enum: Seed_Origin, Movement, Treatment, Harvest, Sale, Discard)
  - Timestamp (immutable)
  - Details (JSON: relevant info)
  - GoverningAgency (reference)
  - VerificationHash (SHA256 of record for tamper detection)
  - ApprovedBy (user reference)
  - ApprovedDate
```

### 3.2 Event Sourcing (Optional but Recommended)

```sql
Table: PlantEventLog
  - EventID (PK, UUID, sequential)
  - PlantID (FK)
  - EventType (enum from controlled list)
  - EventTimestamp (immutable, when event occurred)
  - RecordedTimestamp (when entered into system)
  - Payload (JSON, event-specific details)
  - RecordedBy (user reference)
  - IPAddress (audit trail)
  - Signature (cryptographic, for compliance)
```

---

## 4. Backend Architecture (C# / .NET 9+)

### 4.1 Project Structure

```
ToDoApi (rename to PlantTrackingApi)
├── Program.cs (startup, DI)
├── appsettings.json (config)
├── appsettings.Development.json
├── appsettings.Production.json
│
├── Controllers/
│   ├── PlantsController.cs
│   ├── BatchesController.cs
│   ├── GrowRoomsController.cs
│   ├── EnvironmentalReadingsController.cs
│   ├── TreatmentsController.cs
│   ├── HarvestController.cs
│   ├── DerivedProductsController.cs
│   ├── ComplianceReportsController.cs
│   └── TestProtocolsController.cs
│
├── Models/
│   ├── Plant.cs
│   ├── Batch.cs
│   ├── GrowRoom.cs
│   ├── GrowZone.cs
│   ├── EnvironmentalReading.cs
│   ├── Treatment.cs
│   ├── HarvestRecord.cs
│   ├── DerivedProduct.cs
│   ├── TestProtocol.cs
│   ├── ComplianceRecord.cs
│   └── PlantEventLog.cs
│
├── DTOs/
│   ├── CreatePlantDto.cs
│   ├── UpdatePlantDto.cs
│   ├── PlantResponseDto.cs
│   ├── EnvironmentalReadingDto.cs
│   ├── TreatmentDto.cs
│   ├── HarvestDto.cs
│   ├── DerivedProductDto.cs
│   ├── ComplianceReportDto.cs
│   └── (corresponding filter/update DTOs)
│
├── Services/
│   ├── IPlantService.cs & PlantService.cs
│   ├── IBatchService.cs & BatchService.cs
│   ├── IEnvironmentalService.cs & EnvironmentalService.cs
│   ├── ITreatmentService.cs & TreatmentService.cs
│   ├── IHarvestService.cs & HarvestService.cs
│   ├── IDerivedProductService.cs & DerivedProductService.cs
│   ├── IComplianceService.cs & ComplianceService.cs
│   ├── ITestProtocolService.cs & TestProtocolService.cs
│   ├── IReportingService.cs & ReportingService.cs
│   └── IQRCodeService.cs & QRCodeService.cs
│
├── Repositories/
│   ├── IRepository.cs (generic base)
│   ├── IPlantRepository.cs & PlantRepository.cs
│   ├── IBatchRepository.cs & BatchRepository.cs
│   ├── IEnvironmentalRepository.cs & EnvironmentalRepository.cs
│   ├── ITreatmentRepository.cs & TreatmentRepository.cs
│   ├── IHarvestRepository.cs & HarvestRepository.cs
│   ├── IDerivedProductRepository.cs & DerivedProductRepository.cs
│   ├── IComplianceRepository.cs & ComplianceRepository.cs
│   └── ITestProtocolRepository.cs & TestProtocolRepository.cs
│
├── Data/
│   ├── ApplicationDbContext.cs (EF Core DbContext)
│   ├── Migrations/
│   └── Seed/
│       └── SeedDataInitializer.cs
│
├── Configurations/
│   ├── DatabaseConfig.cs
│   ├── JwtConfig.cs
│   ├── IoTConfig.cs
│   ├── ComplianceConfig.cs
│   └── ApiConfig.cs
│
├── Validators/
│   ├── CreatePlantValidator.cs
│   ├── EnvironmentalReadingValidator.cs
│   ├── TreatmentValidator.cs
│   ├── HarvestValidator.cs
│   └── DerivedProductValidator.cs
│
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs
│   ├── AuditLoggingMiddleware.cs
│   └── ApiKeyMiddleware.cs (for IoT devices)
│
├── Mappings/
│   └── MappingProfiles.cs (AutoMapper)
│
├── IoT/
│   ├── IIoTDataProcessor.cs
│   ├── MqttDataProcessor.cs (premium tier)
│   ├── SensorDataValidator.cs
│   └── SensorCalibrationService.cs
│
├── Compliance/
│   ├── IComplianceHashGenerator.cs
│   ├── SHA256ComplianceHasher.cs
│   └── ComplianceAuditLogger.cs
│
├── Reporting/
│   ├── IReportGenerator.cs
│   ├── ComplianceReportGenerator.cs
│   ├── ABTestReportGenerator.cs
│   ├── YieldAnalysisReportGenerator.cs
│   └── (export to PDF, CSV, Excel)
│
├── Common/
│   ├── Enums.cs (Status, ProductType, TreatmentType, etc.)
│   ├── Constants.cs
│   ├── Result.cs (Result<T> pattern for error handling)
│   └── PaginationParams.cs
│
└── ToDoApi.csproj (updated with new dependencies)
```

### 4.2 Key NuGet Dependencies

```xml
<!-- Core -->
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" />

<!-- API & Validation -->
<PackageReference Include="FluentValidation.AspNetCore" />
<PackageReference Include="Swashbuckle.AspNetCore" />

<!-- Mapping -->
<PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" />

<!-- IoT / MQTT -->
<PackageReference Include="MQTTnet" />

<!-- QR Code Generation -->
<PackageReference Include="QRCoder" />

<!-- Security / Cryptography -->
<PackageReference Include="System.Security.Cryptography.Algorithms" />

<!-- Reporting -->
<PackageReference Include="itext7" /> <!-- PDF generation -->
<PackageReference Include="ExcelDataReader" />

<!-- Logging -->
<PackageReference Include="Serilog.AspNetCore" />
<PackageReference Include="Serilog.Sinks.Seq" />

<!-- Testing -->
<PackageReference Include="xunit" />
<PackageReference Include="Moq" />
<PackageReference Include="FluentAssertions" />
```

### 4.3 API Endpoints (RESTful)

```
Plants
  GET    /api/v1/plants                           # List plants with filters
  GET    /api/v1/plants/{plantId}                # Get plant details
  POST   /api/v1/plants                          # Create new plant
  PUT    /api/v1/plants/{plantId}                # Update plant status
  POST   /api/v1/plants/{plantId}/tag            # Assign/regenerate QR/RFID
  GET    /api/v1/plants/{plantId}/timeline       # Get plant history

Batches
  GET    /api/v1/batches                         # List A/B test batches
  GET    /api/v1/batches/{batchId}               # Get batch details
  POST   /api/v1/batches                         # Create new A/B test batch
  PUT    /api/v1/batches/{batchId}               # Update batch

Environmental Data
  GET    /api/v1/environmental/readings          # Query sensor data
  POST   /api/v1/environmental/readings          # Log reading (sensor or manual)
  GET    /api/v1/environmental/zones/{zoneId}    # Zone conditions timeline
  GET    /api/v1/environmental/compare           # Compare zone A vs B conditions

Treatments
  GET    /api/v1/treatments                      # List treatments
  POST   /api/v1/treatments                      # Record treatment
  GET    /api/v1/plants/{plantId}/treatments     # Plant treatment history

Harvest
  POST   /api/v1/harvest/{plantId}               # Log harvest
  GET    /api/v1/harvest/{plantId}               # Get harvest record
  GET    /api/v1/harvest/batch/{batchId}         # Batch harvest summary

Derived Products
  POST   /api/v1/derived-products                # Create derived product
  GET    /api/v1/derived-products/{productId}    # Get product details
  GET    /api/v1/plants/{plantId}/derived       # List products from source

Compliance
  GET    /api/v1/compliance/reports              # List compliance records
  GET    /api/v1/compliance/export               # Export for regulatory agency
  POST   /api/v1/compliance/audit-trail          # View immutable audit log
  POST   /api/v1/compliance/verify               # Verify record integrity

Reporting
  GET    /api/v1/reports/yield-analysis          # Yield vs conditions
  GET    /api/v1/reports/ab-test-results         # A/B test comparison
  GET    /api/v1/reports/environmental-trends    # Condition analysis
  GET    /api/v1/reports/compliance-summary      # Regulatory summary
  POST   /api/v1/reports/export/{format}         # Export as PDF/CSV/Excel

Test Protocols
  GET    /api/v1/test-protocols                  # List protocols
  POST   /api/v1/test-protocols                  # Create protocol
  GET    /api/v1/test-protocols/{protocolId}     # Get protocol details
```

### 4.4 Service Layer Example (Plant Service)

```csharp
public interface IPlantService
{
    Task<Result<PlantResponseDto>> CreatePlantAsync(CreatePlantDto dto, CancellationToken ct);
    Task<Result<PlantResponseDto>> GetPlantAsync(Guid plantId, CancellationToken ct);
    Task<Result<PagedResult<PlantResponseDto>>> GetPlantsAsync(
        PlantFilterParams filters, CancellationToken ct);
    Task<Result<PlantResponseDto>> UpdatePlantStatusAsync(
        Guid plantId, PlantStatusUpdateDto dto, CancellationToken ct);
    Task<Result<string>> GenerateQRCodeAsync(Guid plantId, CancellationToken ct);
    Task<Result<IEnumerable<PlantEventDto>>> GetPlantTimelineAsync(
        Guid plantId, CancellationToken ct);
}

public class PlantService : IPlantService
{
    private readonly IPlantRepository _plantRepository;
    private readonly IQRCodeService _qrCodeService;
    private readonly IComplianceService _complianceService;
    private readonly IMapper _mapper;

    public PlantService(
        IPlantRepository plantRepository,
        IQRCodeService qrCodeService,
        IComplianceService complianceService,
        IMapper mapper)
    {
        _plantRepository = plantRepository;
        _qrCodeService = qrCodeService;
        _complianceService = complianceService;
        _mapper = mapper;
    }

    public async Task<Result<PlantResponseDto>> CreatePlantAsync(
        CreatePlantDto dto, CancellationToken ct)
    {
        try
        {
            var plant = new Plant
            {
                Id = Guid.NewGuid(),
                PlantNumber = await _plantRepository.GetNextPlantNumberAsync(dto.BatchId, ct),
                BatchId = dto.BatchId,
                GrowRoomId = dto.GrowRoomId,
                GrowZoneId = dto.GrowZoneId,
                SeedDate = DateTime.UtcNow,
                Status = PlantStatus.Seed
            };

            // Generate QR code
            var qrCodeResult = await _qrCodeService.GenerateAsync(plant.Id, ct);
            if (!qrCodeResult.IsSuccess)
                return Result<PlantResponseDto>.Failure(qrCodeResult.Error);

            plant.QRCode = qrCodeResult.Data;

            await _plantRepository.AddAsync(plant, ct);

            // Log compliance event
            await _complianceService.LogEventAsync(
                new ComplianceEvent
                {
                    PlantId = plant.Id,
                    EventType = ComplianceEventType.SeedPlanted,
                    Timestamp = DateTime.UtcNow,
                    Details = $"Plant {plant.PlantNumber} created in batch {dto.BatchId}"
                }, ct);

            return Result<PlantResponseDto>.Success(_mapper.Map<PlantResponseDto>(plant));
        }
        catch (Exception ex)
        {
            return Result<PlantResponseDto>.Failure($"Failed to create plant: {ex.Message}");
        }
    }

    // Additional methods...
}
```

---

## 5. Frontend Architecture (Angular)

### 5.1 Project Structure

```
todo-client (rename to plant-tracking-client)
├── src/
│   ├── main.ts
│   ├── index.html
│   ├── styles.scss
│   ├── app/
│   │   ├── app.component.ts
│   │   ├── app.component.html
│   │   ├── app.routes.ts
│   │   ├── app.config.ts
│   │   │
│   │   ├── core/
│   │   │   ├── models/
│   │   │   │   ├── plant.model.ts
│   │   │   │   ├── batch.model.ts
│   │   │   │   ├── environmental-reading.model.ts
│   │   │   │   ├── treatment.model.ts
│   │   │   │   ├── harvest-record.model.ts
│   │   │   │   ├── derived-product.model.ts
│   │   │   │   ├── compliance-record.model.ts
│   │   │   │   └── test-protocol.model.ts
│   │   │   │
│   │   │   ├── services/
│   │   │   │   ├── api.service.ts (base HTTP client)
│   │   │   │   ├── plant.service.ts
│   │   │   │   ├── batch.service.ts
│   │   │   │   ├── environmental.service.ts
│   │   │   │   ├── treatment.service.ts
│   │   │   │   ├── harvest.service.ts
│   │   │   │   ├── derived-product.service.ts
│   │   │   │   ├── compliance.service.ts
│   │   │   │   ├── report.service.ts
│   │   │   │   ├── qr-code.service.ts
│   │   │   │   └── auth.service.ts
│   │   │   │
│   │   │   └── interceptors/
│   │   │       ├── auth.interceptor.ts
│   │   │       └── error.interceptor.ts
│   │   │
│   │   ├── features/
│   │   │   ├── dashboard/
│   │   │   │   ├── dashboard.component.ts
│   │   │   │   ├── dashboard.component.html
│   │   │   │   └── dashboard.routes.ts
│   │   │   │
│   │   │   ├── plants/
│   │   │   │   ├── plant-list.component.ts
│   │   │   │   ├── plant-detail.component.ts
│   │   │   │   ├── plant-form.component.ts
│   │   │   │   ├── plant-timeline.component.ts
│   │   │   │   ├── plant-tagging.component.ts
│   │   │   │   └── plants.routes.ts
│   │   │   │
│   │   │   ├── batches/
│   │   │   │   ├── batch-list.component.ts
│   │   │   │   ├── batch-detail.component.ts
│   │   │   │   ├── batch-create.component.ts
│   │   │   │   └── batches.routes.ts
│   │   │   │
│   │   │   ├── environmental/
│   │   │   │   ├── readings-chart.component.ts
│   │   │   │   ├── zone-monitor.component.ts
│   │   │   │   ├── environmental-form.component.ts
│   │   │   │   ├── comparison-view.component.ts
│   │   │   │   └── environmental.routes.ts
│   │   │   │
│   │   │   ├── treatments/
│   │   │   │   ├── treatment-log.component.ts
│   │   │   │   ├── treatment-form.component.ts
│   │   │   │   └── treatments.routes.ts
│   │   │   │
│   │   │   ├── harvest/
│   │   │   │   ├── harvest-form.component.ts
│   │   │   │   ├── harvest-summary.component.ts
│   │   │   │   ├── yield-analysis.component.ts
│   │   │   │   └── harvest.routes.ts
│   │   │   │
│   │   │   ├── derived-products/
│   │   │   │   ├── product-list.component.ts
│   │   │   │   ├── product-form.component.ts
│   │   │   │   ├── product-detail.component.ts
│   │   │   │   └── derived-products.routes.ts
│   │   │   │
│   │   │   ├── compliance/
│   │   │   │   ├── audit-trail.component.ts
│   │   │   │   ├── compliance-report.component.ts
│   │   │   │   ├── export-wizard.component.ts
│   │   │   │   └── compliance.routes.ts
│   │   │   │
│   │   │   ├── reporting/
│   │   │   │   ├── ab-test-results.component.ts
│   │   │   │   ├── yield-analysis.component.ts
│   │   │   │   ├── environmental-trends.component.ts
│   │   │   │   ├── report-viewer.component.ts
│   │   │   │   └── reporting.routes.ts
│   │   │   │
│   │   │   └── qr-scanner/
│   │   │       ├── qr-scanner.component.ts
│   │   │       ├── qr-display.component.ts
│   │   │       └── qr-scanner.routes.ts
│   │   │
│   │   └── shared/
│   │       ├── components/
│   │       │   ├── navigation.component.ts
│   │       │   ├── sidebar.component.ts
│   │       │   ├── header.component.ts
│   │       │   ├── chart.component.ts
│   │       │   ├── data-table.component.ts
│   │       │   ├── status-badge.component.ts
│   │       │   ├── modal.component.ts
│   │       │   ├── loading-spinner.component.ts
│   │       │   └── toast-notification.component.ts
│   │       │
│   │       ├── directives/
│   │       │   ├── highlight.directive.ts
│   │       │   └── loading.directive.ts
│   │       │
│   │       ├── pipes/
│   │       │   ├── date-format.pipe.ts
│   │       │   ├── temperature-unit.pipe.ts
│   │       │   └── plant-status.pipe.ts
│   │       │
│   │       └── utils/
│   │           ├── date.utils.ts
│   │           ├── validation.utils.ts
│   │           └── storage.utils.ts
│   │
│   └── environments/
│       ├── environment.ts
│       └── environment.development.ts
│
├── angular.json
├── tsconfig.json
├── package.json
└── README.md
```

### 5.2 Key Dependencies (package.json)

```json
{
  "dependencies": {
    "@angular/animations": "^18.0.0",
    "@angular/common": "^18.0.0",
    "@angular/compiler": "^18.0.0",
    "@angular/core": "^18.0.0",
    "@angular/forms": "^18.0.0",
    "@angular/platform-browser": "^18.0.0",
    "@angular/platform-browser-dynamic": "^18.0.0",
    "@angular/router": "^18.0.0",
    "rxjs": "~7.8.0",
    "tslib": "^2.3.0",
    "zone.js": "~0.14.2",
    
    "@angular/material": "^18.0.0",
    "@angular/cdk": "^18.0.0",
    "chart.js": "^4.4.0",
    "ng2-charts": "^4.1.0",
    "qrcode.js": "^1.5.3",
    "jsqr": "^1.4.0",
    "date-fns": "^3.0.0",
    "@ngx-translate/core": "^16.0.0",
    "@ngx-translate/http-loader": "^16.0.0"
  },
  "devDependencies": {
    "@angular-devkit/build-angular": "^18.0.0",
    "@angular/cli": "^18.0.0",
    "@angular/compiler-cli": "^18.0.0",
    "@types/jasmine": "~5.1.0",
    "jasmine-core": "~5.1.0",
    "karma": "~6.4.0",
    "karma-chrome-launcher": "~3.2.0",
    "karma-coverage": "~2.2.0",
    "karma-jasmine": "~5.1.0",
    "karma-jasmine-html-reporter": "~2.1.0",
    "typescript": "~5.4.2"
  }
}
```

### 5.3 Key UI Components

```typescript
// Plant Dashboard Component
@Component({
  selector: 'app-dashboard',
  template: `
    <div class="dashboard-grid">
      <div class="card active-plants">
        <h3>Active Plants</h3>
        <div class="metric">{{ activePlantCount }}</div>
      </div>
      
      <div class="card batch-summary">
        <h3>A/B Test Batches</h3>
        <app-data-table [data]="batches"></app-data-table>
      </div>
      
      <div class="card environmental">
        <h3>Current Conditions</h3>
        <app-chart [data]="environmentalData"></app-chart>
      </div>
      
      <div class="card yield-progress">
        <h3>Expected Yield</h3>
        <div class="progress-bar">{{ yieldProgress }}%</div>
      </div>
    </div>
  `
})
export class DashboardComponent implements OnInit {
  // Component logic
}

// Plant Timeline Component
@Component({
  selector: 'app-plant-timeline',
  template: `
    <div class="timeline">
      <div *ngFor="let event of events" class="event">
        <div class="event-date">{{ event.date | dateFormat }}</div>
        <div class="event-type">{{ event.type | plantStatus }}</div>
        <div class="event-details">{{ event.details }}</div>
      </div>
    </div>
  `
})
export class PlantTimelineComponent {
  // Component logic
}

// Environmental Comparison Component
@Component({
  selector: 'app-environmental-comparison',
  template: `
    <div class="comparison">
      <div class="zone zone-a">
        <h3>Zone A (Test Protocol 1)</h3>
        <app-chart [data]="zoneAData"></app-chart>
      </div>
      <div class="zone zone-b">
        <h3>Zone B (Test Protocol 2)</h3>
        <app-chart [data]="zoneBData"></app-chart>
      </div>
      <div class="results">
        <h3>Results</h3>
        <p>Zone A Yield: {{ zoneAYield }}g</p>
        <p>Zone B Yield: {{ zoneBYield }}g</p>
        <p>Difference: {{ yieldDifference }}%</p>
      </div>
    </div>
  `
})
export class EnvironmentalComparisonComponent {
  // Component logic
}

// QR Scanner Component
@Component({
  selector: 'app-qr-scanner',
  template: `
    <div class="scanner">
      <video #videoElement></video>
      <div *ngIf="scannedData" class="result">
        <h3>Plant Found</h3>
        <p>Plant ID: {{ scannedData.plantId }}</p>
        <p>Status: {{ scannedData.status }}</p>
        <a [routerLink]="['/plants', scannedData.plantId]">View Details</a>
      </div>
    </div>
  `
})
export class QRScannerComponent {
  // Component logic using jsqr library
}

// Compliance Export Component
@Component({
  selector: 'app-compliance-export',
  template: `
    <div class="export-wizard">
      <div class="format-selector">
        <button (click)="exportPDF()">Export as PDF</button>
        <button (click)="exportCSV()">Export as CSV</button>
        <button (click)="exportJSON()">Export as JSON</button>
      </div>
      <div *ngIf="exportProgress" class="progress">
        {{ exportProgress }}%
      </div>
    </div>
  `
})
export class ComplianceExportComponent {
  // Component logic for compliance report export
}
```

---

## 6. IoT Integration & Data Flow

### 6.1 Premium Tier: MQTT Real-Time Data

```
IoT Devices
├── Temperature Sensors → MQTT Broker
├── Humidity Sensors → MQTT Broker
├── CO2 Monitor → MQTT Broker
├── Light Meter → MQTT Broker
├── RFID Readers → MQTT Broker
└── Camera Systems → MQTT Broker

MQTT Topic Structure:
  grow/{facilityId}/{roomId}/{zoneId}/temperature
  grow/{facilityId}/{roomId}/{zoneId}/humidity
  grow/{facilityId}/{roomId}/{zoneId}/co2
  grow/{facilityId}/{roomId}/{zoneId}/light/par
  grow/{facilityId}/{roomId}/{zoneId}/airflow
  grow/{facilityId}/{roomId}/{zoneId}/rfid/scan

Backend: MqttDataProcessor
├── Subscribes to all topics
├── Validates sensor data
├── Applies calibration factors
├── Stores in EnvironmentalReadings
└── Triggers alerts if thresholds exceeded
```

### 6.2 Basic Tier: Manual Data Entry

```
User Interface
├── Environmental Reading Form
│   ├── Zone selector
│   ├── Temperature input
│   ├── Humidity input
│   ├── CO2 input
│   ├── Light intensity input
│   └── Timestamp (defaults to now)
├── QR/RFID Scanner
│   └── Plant lookup by scan
└── Treatment Logger
    ├── Product selector
    ├── Dosage input
    └── Application method selector
```

### 6.3 Data Validation & Anomaly Detection

```csharp
public class SensorDataValidator
{
    public ValidationResult ValidateTemperature(double temp, Guid zoneId)
    {
        // Check physical limits: -50°C to 60°C
        // Check zone-specific range
        // Compare to historical average
        // Flag if deviation > 3 std dev
    }

    public ValidationResult ValidateHumidity(double rh)
    {
        // Check range 0-100%
        // Flag if inconsistent with temperature (dewpoint check)
    }

    public ValidationResult ValidateCO2(double ppm)
    {
        // Check range 300-2000 ppm typical
        // Flag sudden changes
    }
}
```

---

## 7. Compliance & Audit Trail

### 7.1 Immutable Event Log

```
Every state change triggers:
1. Event creation with cryptographic hash
2. Timestamp from authoritative source (NTP)
3. User authentication & authorization check
4. SHA256 signature of all previous events
5. Storage in write-once append log

Compliance Audit Trail includes:
- Plant creation, stage transitions
- All treatments applied
- Environmental readings (with source: sensor vs manual)
- Harvest and yield data
- Derived product creation
- All edits with "before/after" values
- Who made each change and when
```

### 7.2 Regulatory Export Format

```
Exportable Formats:
1. JSON with canonical field mapping per jurisdiction
2. PDF report with QR codes for verification
3. CSV for import to regulatory databases
4. Blockchain-ready format (optional, for high-security needs)

Reports include:
- Complete plant lineage
- All treatments with dates and quantities
- Environmental conditions during growth
- Yield results
- Testing results (cannabinoid profiles, pesticide residue)
- Chain of custody for derived products
- Signatures and verification hashes
```

---

## 8. A/B Testing & Analytics

### 8.1 Test Protocol Definition

```
Protocol Fields:
├── Lighting
│   ├── Spectrum (spectrum chart with wavelengths)
│   ├── Intensity (PPFD in μmol/m²/s)
│   ├── Photoperiod (hours/day)
│   └── Photo/dark timing schedule
├── Nutrients
│   ├── N-P-K ratio
│   ├── Micronutrient mix
│   ├── EC/PPM target
│   └── pH range
├── Environmental
│   ├── Temperature day/night
│   ├── Humidity day/night
│   ├── CO2 level
│   └── VPD target
└── Air Movement
    ├── Airflow strategy (circulation pattern)
    ├── Fan speed/percentage
    └── Air exchange rate

Batch Correlation:
- Batch ← assigned to single TestProtocol
- Multiple batches can use same protocol (replication)
- TestProtocol versioning for tracking changes
```

### 8.2 Analysis Dashboard

```
Comparative Metrics (Single Variable A/B):
- Direct comparison of two batches with same origin
- Variable isolation (e.g., Light Spectrum A vs B)
- Yield per plant (grams dry weight)
- Yield per m² (grams/m²)
- Quality grading distribution

Analysis Tools:
- Side-by-side visual comparison
- Delta calculation (Difference %)
- Simple trend lines
- "Winner" declaration for future protocols
```

---

## 9. Integration Points & APIs

### 9.1 External Integrations

```
1. MasterTag API
   - Validate tag authenticity
   - Track tag licensing
   - Generate replacement tags
   - Retrieve tag metadata

2. Environmental Sensor APIs
   - Pull calibration data
   - Update firmware
   - Retrieve sensor logs
   - Configure alert thresholds

3. Laboratory Testing Services
   - Submit samples for analysis
   - Receive cannabinoid profiles
   - Log results to plant record
   - Export for compliance

4. Payment Processing (optional)
   - Track costs per batch
   - Calculate ROI
   - Invoice generation

5. Weather API (optional)
   - Outdoor grow operations
   - Correlate outdoor conditions
   - Plan harvest timing
```

### 9.2 Webhook Events

```
Backend emits webhooks for:
- Plant status transitions
- Environmental threshold breaches
- Treatment applications
- Harvest completion
- Compliance records created
- Report generation complete

Frontend can subscribe to:
- Real-time notifications
- Alert escalations
- Report ready notifications
```

---

## 10. Security & Authentication

### 10.1 User Roles & Permissions

```
Roles:
├── Admin
│   └── Can: create users, manage facilities, view all data, export compliance
├── Grower Lead
│   └── Can: manage plants/batches, log treatments/harvests, view analytics
├── Data Entry Tech
│   └── Can: scan tags, log environmental readings, record treatments
├── Compliance Officer
│   └── Can: view audit trail, generate reports, export for regulators
├── Analyst
│   └── Can: view analytics, create custom reports, design A/B tests
└── Read-Only Viewer
    └── Can: view dashboards, read reports (no modifications)
```

### 10.2 Security Measures

```
✓ JWT authentication with refresh tokens
✓ Role-based access control (RBAC)
✓ Audit logging of all data access
✓ Encryption at rest (database)
✓ Encryption in transit (HTTPS/TLS)
✓ API key authentication for IoT devices
✓ Rate limiting on API endpoints
✓ CSRF protection on state-changing operations
✓ Input validation & sanitization
✓ SQL injection prevention (parameterized queries)
✓ XSS protection
✓ Compliance record cryptographic signing
```

---

## 11. Deployment & Scaling

### 11.1 Deployment Architecture

```
Development:
├── LocalDB (development SQLite or SQL Server Express)
├── Local MQTT broker (Mosquitto)
└── Angular dev server (npm start)

Production (Azure Cloud):
├── Azure SQL Database (Managed Instance)
├── Azure App Service (Backend API)
├── Azure Storage (Blob storage for reports/exports)
├── Azure IoT Hub (Device provisioning & data ingestion)
├── Azure Static Web Apps (Frontend PWA)
├── Azure Application Insights (Monitoring)
└── Azure Key Vault (Secrets management)
```

### 11.2 Database Scaling

```
Partitioning Strategy for EnvironmentalReadings:
- Partition by ZoneId (hot zones get separate tables)
- Partition by date range (monthly archives)
- Archive old readings to cold storage after 12 months
- Maintain aggregate tables for analytics

Indexing:
- Primary: (PlantId, CreatedAt)
- Secondary: (ZoneId, Timestamp)
- Secondary: (BatchId, Status)
- Full-text on treatment notes and compliance records
```

---

## 12. Development Roadmap

### Phase 1: MVP (Weeks 1-4)
- [ ] Mobile-First PWA Setup (Manifest, Service Worker)
- [ ] Basic plant CRUD operations
- [ ] Manual environmental data entry
- [ ] QR code generation and scanning (Camera integration)
- [ ] Simple compliance audit log
- [ ] Basic dashboards (plant count, stage distribution)

### Phase 2: A/B Testing Foundation (Weeks 5-8)
- [ ] Test protocol definitions (Single Variable)
- [ ] Batch grouping with protocol assignment
- [ ] Environmental comparison views
- [ ] Basic yield analysis
- [ ] Harvest record logging

### Phase 3: IoT Integration (Weeks 9-12)
- [ ] Azure IoT Hub setup
- [ ] Real-time sensor data ingestion
- [ ] Sensor calibration tools
- [ ] Alert thresholds and notifications
- [ ] IoT device management dashboard

### Phase 4: Advanced Analytics (Weeks 13-16)
- [ ] Statistical analysis engine
- [ ] Multi-variable correlation analysis
- [ ] Predictive yield modeling
- [ ] Report generation (PDF, CSV, Excel)
- [ ] Custom report builder

### Phase 5: Regulatory Compliance (Weeks 17-20)
- [ ] Compliance report generator
- [ ] Cryptographic signing of records
- [ ] Export wizards for regulatory formats
- [ ] Audit trail verification tools
- [ ] Multi-jurisdiction rule engine

### Phase 6: Advanced Features (Weeks 21+)
- [ ] Derived product tracking
- [ ] Clone lineage tracking
- [ ] Multi-facility management
- [ ] Mobile app (React Native)
- [ ] Blockchain integration (optional)
- [ ] Machine learning yield prediction
- [ ] Integration with laboratory testing services

---

## 13. Vibe-Coding Guidelines

### 13.1 Code Quality Standards

```
✓ Clean Architecture principles
✓ SOLID principles adherence
✓ Repository pattern for data access
✓ Service layer for business logic
✓ Dependency injection throughout
✓ Comprehensive error handling
✓ Logging at appropriate levels (Debug, Info, Warning, Error)
✓ Unit tests for services and repositories
✓ Integration tests for API endpoints
✓ E2E tests for critical workflows
```

### 13.2 Naming Conventions

```
C# Backend:
- PascalCase for class, method, property names
- camelCase for local variables
- UPPER_SNAKE_CASE for constants
- Prefix interfaces with I (IPlantService)
- Use descriptive names (GetPlantsByBatchAsync not GetPlants)

TypeScript Frontend:
- PascalCase for classes and components
- camelCase for methods, properties, variables
- kebab-case for file names (plant-list.component.ts)
- Suffix components with .component (PlantListComponent)
- Suffix services with .service (PlantService)

Database:
- PascalCase for table names
- camelCase for column names
- _Id suffix for foreign keys
- Is prefix for boolean columns
```

### 13.3 Logging & Monitoring

```csharp
// Structured logging approach
_logger.LogInformation(
    "Plant {PlantId} transitioned from {OldStatus} to {NewStatus}",
    plant.Id, oldStatus, newStatus);

// Error logging with context
_logger.LogError(
    new InvalidOperationException("treatment"),
    "Failed to apply treatment to plant {PlantId}: {Details}",
    plantId, ex.Message);
```

### 13.4 Error Handling Pattern

```csharp
// Use Result<T> pattern instead of exceptions for expected errors
public class Result<T>
{
    public bool IsSuccess { get; }
    public T Data { get; }
    public string Error { get; }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static Result<T> Failure(string error) => new() { IsSuccess = false, Error = error };
}

// In controllers:
var result = await _service.ProcessAsync(id);
if (!result.IsSuccess)
    return BadRequest(new { error = result.Error });
    
return Ok(result.Data);
```

---

## 14. Testing Strategy

### 14.1 Unit Tests

```csharp
[TestClass]
public class PlantServiceTests
{
    private Mock<IPlantRepository> _mockRepository;
    private Mock<IQRCodeService> _mockQRService;
    private Mock<IComplianceService> _mockComplianceService;
    private PlantService _service;

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IPlantRepository>();
        _mockQRService = new Mock<IQRCodeService>();
        _mockComplianceService = new Mock<IComplianceService>();
        _service = new PlantService(
            _mockRepository.Object,
            _mockQRService.Object,
            _mockComplianceService.Object,
            /* mapper */);
    }

    [TestMethod]
    public async Task CreatePlantAsync_WithValidInput_ReturnsSuccessResult()
    {
        // Arrange
        var dto = new CreatePlantDto { /* ... */ };
        _mockQRService.Setup(x => x.GenerateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Success("qr_code_data"));

        // Act
        var result = await _service.CreatePlantAsync(dto, CancellationToken.None);

        // Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Data);
        _mockRepository.Verify(x => x.AddAsync(It.IsAny<Plant>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
```

### 14.2 Integration Tests

```csharp
[TestClass]
public class PlantsControllerIntegrationTests
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    [TestInitialize]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [TestMethod]
    public async Task PostCreatePlant_WithValidData_Returns201Created()
    {
        // Arrange
        var createDto = new CreatePlantDto { /* ... */ };
        var content = JsonContent.Create(createDto);

        // Act
        var response = await _client.PostAsync("/api/v1/plants", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        var responseData = await response.Content.ReadAsAsync<PlantResponseDto>();
        Assert.IsNotNull(responseData.Id);
    }
}
```

---

## 15. Documentation & Knowledge Base

### 15.1 API Documentation

```
Use Swagger/OpenAPI for auto-generated docs
- Document all endpoints
- Include request/response examples
- Document error codes and meanings
- Version API endpoints (v1, v2, etc.)
- Maintain changelog of API changes
```

### 15.2 Runbooks

```
Operational Documentation:
- How to start/stop services
- How to backup/restore database
- How to calibrate sensors
- How to troubleshoot MQTT connection issues
- How to generate compliance reports
- How to handle data recovery scenarios
```

---

## 16. Success Metrics & KPIs

```
User Adoption:
- Daily active users
- Feature adoption rate
- User retention after 30/90 days

System Performance:
- API response time (target: <500ms p95)
- Data ingestion throughput (sensors/minute)
- Report generation time (target: <30s)
- System uptime (target: 99.9%)

Business Metrics:
- Compliance violations prevented
- A/B test insights generated
- Average yield improvement from insights
- ROI on IoT sensor investment
- Cost per gram reduced through optimization

Data Quality:
- Environmental reading data completeness
- Treatment record accuracy
- Compliance record integrity
```

---

## 17. Conclusion

This architecture provides a scalable, compliant, and feature-rich platform for cannabis cultivation monitoring and documentation. The dual-tier approach (premium RFID vs. basic manual) enables market accessibility across different grower sizes and budgets.

Key differentiators:
- **Compliance-first design** with immutable audit trails
- **A/B testing framework** built into core data model
- **Flexible scaling** from small grower to enterprise
- **MasterTag integration** for physical plant identification
- **Real-time IoT** capability (premium) with fallback to manual (basic)
- **Regulatory export** ready for legal jurisdictions

The codebase prioritizes maintainability, testability, and extensibility to support future feature additions and regulatory changes.


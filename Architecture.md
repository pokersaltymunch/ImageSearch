# AI Image Metadata Search Application - Architecture

## Overview
A C# .NET Windows Forms application for extracting and searching metadata from AI-generated images, with focus on ComfyUI workflow data.

## Technology Stack
- **Framework**: .NET 8 (LTS)
- **UI**: Windows Forms with modern styling
- **Metadata Extraction**: System.Drawing, MetadataExtractor, custom parsers
- **Threading**: BackgroundWorker, Task-based async operations
- **Data Storage**: In-memory collections with potential for future database integration

## System Architecture

```mermaid
graph TB
    subgraph "UI Layer"
        MF[Main Form<br/>SplitContainer Layout]
        SP[Search Panel<br/>Left Side]
        RG[Results Grid<br/>Right Side]
        DV[Detail View<br/>Bottom/Modal]
    end
    
    subgraph "Business Logic Layer"
        FM[File Manager<br/>Folder Discovery]
        ME[Metadata Extractor<br/>EXIF + ComfyUI + Custom]
        FS[Filter Service<br/>Real-time Search]
        PP[Performance Manager<br/>Background Processing]
    end
    
    subgraph "Data Layer"
        IM[ImageMetadata Model]
        LC[List<ImageMetadata>]
        EL[Error Logger]
    end
    
    subgraph "External Dependencies"
        FD[FolderBrowserDialog]
        MD[MetadataExtractor Library]
        SD[System.Drawing]
    end
    
    MF --> SP
    MF --> RG
    MF --> DV
    SP --> FS
    RG --> FS
    DV --> IM
    
    FM --> ME
    ME --> IM
    FS --> LC
    FS --> IM
    PP --> FM
    PP --> ME
    
    IM --> LC
    ME --> EL
    FD --> FM
    MD --> ME
    SD --> ME
```

## Key Components

### 1. Main Form (Form1.cs)
- **Layout**: SplitContainer with resizable panels
- **Left Panel**: Search controls and filters
- **Right Panel**: Results grid with optional detail view
- **Menu**: File, Edit, View, Help menus
- **Status**: Progress indicators and status messages

### 2. ImageMetadata Model (ImageMetadata.cs)
```csharp
public class ImageMetadata
{
    // File Properties
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public long FileSize { get; set; }
    public DateTime FileDate { get; set; }
    
    // Standard EXIF Properties
    public DateTime? DateTaken { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public string CameraModel { get; set; }
    public string Make { get; set; }
    public string Software { get; set; }
    
    // ComfyUI-Specific Properties
    public string Prompt { get; set; }
    public string ModelName { get; set; }
    public List<string> LoRAs { get; set; }
    public Dictionary<string, object> NodeConfigurations { get; set; }
    public string Sampler { get; set; }
    public int? Seed { get; set; }
    public int? Steps { get; set; }
    public float? CFGScale { get; set; }
    
    // Custom Properties
    public string CustomJson { get; set; }
    public Dictionary<string, string> AdditionalMetadata { get; set; }
    
    // UI Properties
    public Image Thumbnail { get; set; }
    public bool HasComfyUIMetadata { get; set; }
}
```

### 3. Metadata Extraction Strategy
The application will check multiple sources in order of priority:

1. **EXIF Metadata** (System.Drawing/MetadataExtractor)
   - Standard properties: Date, dimensions, camera info
   - Custom tags: ComfyUI-specific data if stored as EXIF

2. **XMP Metadata** (MetadataExtractor)
   - Embedded JSON data
   - Custom namespaces for ComfyUI

3. **File Comments** (System.Drawing)
   - Text-based metadata in image comments
   - JSON parsing if applicable

4. **Sidecar Files** (Optional)
   - .json files with same name as image
   - Fallback if embedded metadata not found

### 4. Search and Filter Architecture
```mermaid
graph LR
    SQ[Search Query] --> FS[Filter Service]
    FD[Date Range] --> FS
    MD[Model Dropdown] --> FS
    SD[Sampler Dropdown] --> FS
    FS --> LC[Metadata Collection]
    LC --> RG[Results Grid]
```

### 5. Performance Optimization
- **Background Processing**: Use Task.Run for metadata extraction
- **Lazy Loading**: Load thumbnails on demand
- **Pagination**: Process results in batches for large collections
- **Caching**: Cache extracted metadata to avoid reprocessing
- **Progress Indicators**: Show real-time progress during processing

### 6. Error Handling Strategy
- **File Validation**: Check file integrity before processing
- **Graceful Degradation**: Continue processing if one file fails
- **Logging**: Detailed error logging with timestamps
- **User Feedback**: Clear error messages in UI
- **Recovery Options**: Skip or retry failed files

## UI Layout Details

### Left Panel (Search Panel)
- **Folder Selection**: Button + path display
- **Search Textbox**: Real-time keyword search
- **Filters GroupBox**:
  - Date range picker (From/To)
  - Model name dropdown (populated from data)
  - Sampler type dropdown
  - Seed range input
  - LoRA filter checkbox
- **Options GroupBox**:
  - Include thumbnails checkbox
  - Show hidden files checkbox
  - Max results input
- **Process Button**: Start metadata extraction

### Right Panel (Results Grid)
- **DataGridView**: Display key metadata columns
- **Columns**: Thumbnail, Filename, Date, Model, Prompt (truncated), Seed
- **Context Menu**: Open file, view details, export metadata
- **Status Bar**: Result count, selected item info

### Detail View (Modal/Panel)
- **TabControl**: Organized metadata sections
  - General: File info, EXIF data
  - ComfyUI: Workflow details, nodes, settings
  - Custom: JSON metadata, additional properties
- **Actions**: Export, copy, open external editor

## Implementation Phases

### Phase 1: Core Infrastructure
1. Set up project structure
2. Create main form layout
3. Implement folder browsing
4. Create ImageMetadata model

### Phase 2: Metadata Extraction
1. Implement EXIF extraction
2. Add ComfyUI-specific parsing
3. Create custom JSON extraction
4. Add error handling and logging

### Phase 3: Search and Display
1. Build search interface
2. Implement real-time filtering
3. Create results grid with thumbnails
4. Add detail view functionality

### Phase 4: Performance & Polish
1. Add background processing
2. Implement pagination
3. Optimize UI responsiveness
4. Add configuration options
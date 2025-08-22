# AI Image Metadata Search

A powerful C# .NET Windows Forms application for extracting and searching metadata from AI-generated images, with special focus on ComfyUI workflow data.

## Features

### Core Functionality
- **Folder Browser**: Select folders containing AI-generated images
- **Format Support**: Parse JPEG, PNG, and WEBP image formats
- **Metadata Extraction**: Extract comprehensive metadata from multiple sources
- **Search Interface**: Real-time search with advanced filtering options
- **Grid Display**: Scrollable grid with thumbnails and key metadata
- **Detail View**: Comprehensive metadata display with organized sections

### Metadata Types Supported
- **Standard EXIF Properties**: Date, dimensions, camera model, GPS data
- **ComfyUI-Specific Properties**: Prompts, models, LoRAs, node configurations, sampler settings, seeds
- **Custom JSON Metadata**: Embedded JSON in image comments or XMP fields
- **Additional Metadata**: Extended properties and custom fields

### Advanced Features
- **Performance Optimization**: Background processing with Task-based operations
- **Pagination**: Handle large collections efficiently
- **Error Handling**: Comprehensive error logging and graceful degradation
- **Configuration Management**: Persistent settings and preferences
- **Export Functionality**: Export metadata in various formats

## Architecture

### Technology Stack
- **Framework**: .NET 8 LTS
- **UI**: Windows Forms with modern styling
- **Metadata Extraction**: System.Drawing, MetadataExtractor, custom parsers
- **Threading**: Background processing with async/await
- **Data Storage**: In-memory collections with caching

### Project Structure
```
ImageSearch/
├── Models/
│   └── ImageMetadata.cs          # Core metadata model
├── Services/
│   ├── FileDiscoveryService.cs   # File discovery and validation
│   ├── MetadataExtractor.cs     # EXIF and custom metadata extraction
│   ├── PerformanceManager.cs    # Background processing optimization
│   └── PaginationService.cs      # Large collection pagination
├── UI/
│   ├── FormMain.cs              # Main application form
│   └── Controls/
│       ├── SearchPanel.cs       # Search and filter controls
│       ├── ResultsDataGridView.cs # Results grid with thumbnails
│       └── DetailView.cs        # Detailed metadata view
├── Utils/
│   ├── Logger.cs               # Error handling and logging
│   └── ConfigurationManager.cs  # Settings and preferences
├── Program.cs                   # Application entry point
└── ImageSearch.csproj           # Project configuration
```

## Getting Started

### Prerequisites
- .NET 8 SDK or later
- Windows operating system
- Visual Studio 2022 (recommended) or VS Code with C# extension

### Installation
1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd ImageSearch
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the solution:
   ```bash
   dotnet build
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

### Usage
1. **Select Folder**: Click "Browse" to select a folder containing AI-generated images
2. **Process Images**: The application will automatically discover and process supported image formats
3. **Search and Filter**: Use the search panel to find specific images using various criteria
4. **View Results**: Browse results in the grid view and click on items for detailed information
5. **Export Data**: Export metadata using the export functionality

## Configuration

The application stores configuration in `%LocalAppData%\ImageSearch\config.json`. You can customize:

- **Thumbnail Settings**: Size, quality, and display options
- **Search Settings**: Real-time search behavior and field selection
- **UI Settings**: Theme, fonts, and window preferences
- **Export Settings**: Default format and options
- **Logging Settings**: Log levels and output destinations

## Metadata Extraction

### EXIF Data
The application extracts standard EXIF metadata including:
- Date and time information
- Image dimensions and camera details
- GPS coordinates (if available)
- Technical specifications (ISO, aperture, shutter speed)

### ComfyUI Metadata
Special handling for ComfyUI workflow data:
- Generation prompts and parameters
- Model and LoRA information
- Node configurations and connections
- Sampler settings and seeds
- Workflow JSON data

### Custom Metadata
Support for custom JSON metadata embedded in:
- Image comments
- XMP metadata fields
- Sidecar JSON files

## Performance Features

### Background Processing
- Non-blocking UI during metadata extraction
- Progress indicators and status updates
- Cancellation support for long operations

### Pagination
- Efficient handling of large collections
- Configurable page sizes
- Smart page navigation

### Caching
- Thumbnail caching for improved performance
- Metadata caching to avoid reprocessing
- Intelligent memory management

## Error Handling

### Comprehensive Logging
- Detailed error logging with timestamps
- Multiple output destinations (file, event log, console)
- Configurable log levels

### Graceful Degradation
- Continue processing if individual files fail
- User-friendly error messages
- Error recovery options

### Debug Tools
- Detailed error dialog with stack traces
- Log viewer and management tools
- Performance monitoring

## Development

### Building from Source
1. Ensure .NET 8 SDK is installed
2. Clone the repository
3. Restore dependencies: `dotnet restore`
4. Build: `dotnet build`
5. Run: `dotnet run`

### Code Structure
- **Models**: Data structures and business objects
- **Services**: Business logic and data processing
- **UI**: User interface components
- **Utils**: Helper classes and utilities

### Testing
The application includes comprehensive error handling and logging. For testing:
- Use sample images with various metadata formats
- Test with large collections to verify performance
- Verify error handling with corrupted files

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License. See the LICENSE file for details.

## Support

For issues and questions:
1. Check the logs in `%LocalAppData%\ImageSearch\logs\`
2. Review the error dialog for detailed information
3. Create an issue in the repository with error details

## Roadmap

### Planned Features
- Database integration for large collections
- Advanced search with regex and boolean operators
- Batch export functionality
- Plugin system for custom metadata extractors
- Web interface for remote access
- Machine learning-based image similarity search

### Performance Improvements
- GPU acceleration for thumbnail generation
- Distributed processing for very large collections
- SSD caching for faster access
- Background indexing for new files

### UI Enhancements
- Dark theme support
- Customizable grid columns
- Advanced filtering with saved presets
- Interactive data visualization
- Keyboard shortcuts and accessibility features

---

**Note**: This application is designed for Windows and requires .NET 8 runtime. The metadata extraction capabilities are specifically optimized for AI-generated images from ComfyUI workflows but can handle standard images as well.
# LetsGoBiking - Biking Itinerary Planner

A web-based application for planning biking itineraries with real-time bike station availability and route optimization. The system combines WCF services, caching, ActiveMQ messaging, and a web frontend to provide an interactive route planning experience.

---

## How to Run

### Option 1: Running with the Batch File (Recommended)

The project includes a `PROJECT-STARTUP.bat` batch file that automatically starts all required services.

**Prerequisites:**
- ActiveMQ installed and available in your system PATH
- Python installed (such that `py -m http.server 5500` works)

**Steps:**
1. Right-click `PROJECT-STARTUP.bat` and select **"Run as administrator"**
2. The batch file will automatically:
   - Start ActiveMQ
   - Launch the ActiveMQ Mock service
   - Start the Cache server
   - Start the Middleware server
   - Start the frontend web server on port 5500

3. Once all services are running, open your browser and navigate to:
   ```
   http://localhost:5500/
   ```

### Option 2: Running from Visual Studio

If you prefer to run the project from Visual Studio, you'll need to make some configuration changes:

**Prerequisites:**
- Visual Studio (with .NET Framework 4.7.2 and .NET 9.0 support)
- ActiveMQ running separately
- Python web server running separately

**Configuration Steps:**

1. **Update Cache Project:**
   - Open `Cache/configForVSrunning.txt`
   - Copy the entire contents
   - Replace the contents of `Cache/App.config` with the copied configuration
   - In the Cache project properties, change the **Output Type** from "Console Application" to **"Class Library"**

2. **Update ProjectMiddleware Project:**
   - Open `ProjectMiddleware/configForVSrunning.txt`
   - Copy the entire contents
   - Replace the contents of `ProjectMiddleware/App.config` with the copied configuration
   - In the ProjectMiddleware project properties, change the **Output Type** from "Console Application" to **"Class Library"**

3. **Start Services Manually:**
   - Start ActiveMQ from the command line
   - Run ActiveMqMock from Visual Studio or command line
   - Start the Cache project from Visual Studio
   - Start the ProjectMiddleware project from Visual Studio
   - Navigate to the `ProjectMiddleware` folder and run: `py -m http.server 5500`

4. **Access the Application:**
   - Open your browser and navigate to: `http://localhost:5500/`

---

## Using the Application

### Basic Usage

1. **Access the Web Interface:**
   Navigate to `http://localhost:5500/` after starting all services.

2. **Set Your Route:**
   - **Origin**: Click on the map or use the search bar to set your starting point
   - **Destination**: Switch to "Destination" mode and click on the map or search for your destination
   - There's also 2 buttons for setting your location as origin/destination

3. **Compute Itinerary:**
   - Click the **"Compare"** button to calculate the optimal route
   - The system will show:
     - Walking-only route (baseline)
     - Optimized bike + walking route using available bike stations
     - Route duration and distance comparison

4. **View Results:**
   - The map displays the route with color-coded segments:
     - **Gray**: Baseline walking route
     - **Green**: Walking segments
     - **Blue**: Biking segments
   - The route summary panel shows detailed timing and distance information

5. **Enable Notifications:**
   - Click the **"Connect"** button next to the Notifications tab to connect to ActiveMQ

---

## How It Works

### Architecture Overview

The LetsGoBiking project consists of four main components:

1. **ProjectMiddleware (WCF Service)**
   - Main service layer that handles route calculation requests
   - Communicates with external APIs (OpenRouteService for routing)
   - Manages bike station data and availability
   - Exposes REST endpoints for the frontend
   - Runs on: `http://localhost:8733/Design_Time_Addresses/ProjectMiddleware/Service1/`

2. **Cache (WCF Service)**
   - Caching layer for bike station data and API responses
   - Reduces external API calls and improves performance
   - Stores contract (city) and station information
   - Runs on: `http://localhost:8733/Design_Time_Addresses/Cache/Service1/`

3. **ActiveMqMock**
   - Simulates real-time bike station updates via ActiveMQ messaging
   - Publishes station availability changes
   - Allows the frontend to receive live notifications

4. **Frontend (HTML/CSS/JavaScript)**
   - Interactive map interface using Leaflet.js
   - Address autocomplete using Nominatim API
   - Route visualization and comparison
   - Real-time notifications via ActiveMQ WebSocket connection
   - Served via Python's HTTP server on port 5500

### Data Flow

1. User selects origin and destination points on the map
2. Frontend sends route request to ProjectMiddleware REST API
3. ProjectMiddleware checks Cache for station data
4. If not cached, ProjectMiddleware fetches from external bike-sharing APIs
5. Route calculation uses OpenRouteService API for walking/biking segments
6. Optimized route (with bike stations) is compared against baseline walking route
7. Results are displayed on the map with detailed timing information


### Key Features

- **Smart Route Optimization**: Automatically finds the best combination of walking and biking
- **Station Selection**: Chooses optimal pickup and dropoff stations based on location and availability
- **Caching**: Reduces API calls and improves response times
- **Real-time Updates**: ActiveMQ integration for live updates (weather etc)
- **Visual Comparison**: Side-by-side comparison of walking vs. bike-assisted routes
- **Interactive Map**: Click-to-set points, draggable markers, and route visualization

---

## Technical Details

- **Backend Framework**: .NET Framework 4.7.2 (WCF Services)
- **Mock Service**: .NET 9.0 (Console Application)
- **Frontend**: Vanilla JavaScript with Leaflet.js for maps
- **Messaging**: ActiveMQ for real-time notifications
- **External APIs**:
  - OpenRouteService (routing)
  - Nominatim (geocoding/reverse geocoding)
  - JCDecaux bike-sharing API (station data)
  - OpenStreetMap (the map itself)

---

## Project Structure - short version

```
LetsGoBiking/
├── PROJECT-STARTUP.bat          # Automated startup script
├── ProjectMiddleware/           # Main WCF service
│   ├── Service1.cs              # Service implementation
│   ├── IService1.cs             # Service contract
│   ├── index.html               # Frontend UI
│   ├── app.js                   # Frontend logic
│   ├── styles.css               # Frontend styling
│   ├── App.config               # Service configuration
│   └── configForVSrunning.txt   # Visual Studio config template
├── Cache/                       # Caching WCF service
│   ├── CacheService1.cs         # Cache implementation
│   ├── ICacheService1.cs        # Cache contract
│   ├── App.config               # Cache configuration
│   └── configForVSrunning.txt   # Visual Studio config template
├── ActiveMqMock/                # ActiveMQ mock service
│   └── Program.cs               # Mock implementation
└── ContractsToCoords/           # Utility for contract coordinates
    └── Program.cs
```

---

## Troubleshooting

- **Services won't start**: Make sure you're running the batch file as administrator
- **Port conflicts**: Ensure ports 8733 (services) and 5500 (web server) are available
- **ActiveMQ not found**: Verify ActiveMQ is installed and in your system PATH
- **No route displayed**: Check browser console for API errors; ensure all services are running
- **Notifications not working**: Click "Connect" button and verify ActiveMQ is running

---

# 💖 Dating App

A modern, feature-rich dating application built with ASP.NET Core MVC, featuring Tinder-like swiping, real-time messaging, and a responsive design.

## ✨ Features

- **User Authentication & Profiles** - Secure registration and login with customizable profiles
- **Discover People** - Tinder-like card swiping interface to discover potential matches  
- **Smart Matching** - Algorithm-based matching system with mutual likes
- **Real-time Messaging** - Chat with your matches using SignalR
- **Photo Gallery** - Upload and manage multiple profile photos
- **Responsive Design** - Works seamlessly on desktop, tablet, and mobile devices
- **Modern UI** - Clean, attractive interface built with Bootstrap 5

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core 6.0 MVC
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Real-time Communication**: SignalR
- **Frontend**: Razor Pages, Bootstrap 5, JavaScript ES6
- **Styling**: Custom CSS with Font Awesome icons
- **Containerization**: Docker & Docker Compose
- **Orchestration**: Kubernetes with Helm charts
- **CI/CD**: GitHub Actions

## 🚀 Quick Start

### Prerequisites

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server LocalDB)
- [Docker](https://www.docker.com/get-started) (optional, for containerized deployment)

### Local Development Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/your-org/dating-app.git
   cd dating-app
   ```

2. **Configure the database connection**
   
   Update the connection string in `API/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DatingAppDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Install dependencies and run**
   ```bash
   cd API
   dotnet restore
   dotnet ef database update
   dotnet run
   ```

4. **Access the application**
   - Open your browser and navigate to `https://localhost:5001`
   - Register a new account or login with existing credentials

### Docker Development

1. **Using Docker Compose**
   ```bash
   docker-compose up -d
   ```

2. **Access the application**
   - Application: `http://localhost:5000`
   - Database: SQL Server on `localhost:1433`

## 📋 Database Setup

The application uses Entity Framework Core with SQL Server. The database will be created automatically on first run.

### Manual Migration (if needed)
```bash
cd API
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Seed Data
The application will create default user roles and sample data on first run.

## 🏗️ Architecture

```
Dating-App/
├── API/                          # Main application
│   ├── Controllers/             # MVC Controllers
│   ├── Models/                  # Data models
│   ├── Views/                   # Razor views
│   ├── Data/                    # DbContext and migrations  
│   ├── Services/                # Business logic services
│   ├── Hubs/                    # SignalR hubs
│   └── wwwroot/                 # Static files
├── helm/                        # Kubernetes Helm charts
├── .github/workflows/           # CI/CD pipelines
├── docker-compose.yml           # Container orchestration
└── Dockerfile                   # Container definition
```

## 🎯 Key Components

### Authentication System
- Built on ASP.NET Core Identity
- Secure user registration and login
- Email confirmation support (configurable)
- Password reset functionality

### Matching Algorithm
- Users can like/dislike profiles
- Mutual likes create matches
- Real-time match notifications

### Messaging System  
- Real-time chat using SignalR
- Message history and read receipts
- Only matched users can message each other

### Profile Management
- Complete profile customization
- Photo upload and management
- Location and preference settings

## 🐳 Docker Deployment

### Development Environment
```bash
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f dating-app

# Stop services  
docker-compose down
```

### Production Build
```bash
# Build the image
docker build -t dating-app:latest .

# Run with external database
docker run -d -p 5000:80 \
  -e ConnectionStrings__DefaultConnection="YourConnectionString" \
  dating-app:latest
```

## ☸️ Kubernetes Deployment

### Prerequisites
- Kubernetes cluster
- Helm 3.x installed
- kubectl configured

### Deploy with Helm
```bash
# Add the chart repository
helm repo add dating-app ./helm/dating-app

# Install the application
helm install dating-app ./helm/dating-app \
  --namespace dating-app \
  --create-namespace \
  --set ingress.hosts[0].host=your-domain.com

# Upgrade
helm upgrade dating-app ./helm/dating-app \
  --namespace dating-app
```

### Configuration Options
Edit `helm/dating-app/values.yaml` to customize:
- Replica count
- Resource limits
- Ingress settings
- Database configuration
- Storage options

## 🔧 Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Production) | Development |
| `ConnectionStrings__DefaultConnection` | Database connection string | LocalDB |
| `Logging__LogLevel__Default` | Log level | Information |

### Application Settings

Key configuration options in `appsettings.json`:
- Database connection strings
- Authentication settings  
- Logging configuration
- CORS policies

## 🚀 CI/CD Pipeline

The project includes a GitHub Actions workflow that:

1. **Continuous Integration**
   - Runs tests on pull requests
   - Builds the application
   - Performs security scans

2. **Continuous Deployment**
   - Builds and pushes Docker images to GitHub Container Registry
   - Deploys to Kubernetes using Helm
   - Supports multiple environments

### Setup CI/CD

1. **Configure Secrets** in your GitHub repository:
   - `KUBECONFIG`: Base64 encoded kubeconfig file
   - Additional secrets as needed

2. **Push to main branch** to trigger deployment

## 🧪 Testing

```bash
# Run unit tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 🔒 Security Features

- **Authentication**: Secure user authentication with ASP.NET Identity
- **Authorization**: Role-based access control
- **Input Validation**: Comprehensive input validation and sanitization
- **HTTPS**: SSL/TLS encryption in production
- **CSRF Protection**: Anti-forgery tokens on forms
- **Security Headers**: Proper security headers configured

## 📝 API Documentation

The application includes Swagger/OpenAPI documentation available at:
- Development: `https://localhost:5001/swagger`

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 💡 Support

- **Documentation**: Check this README and inline code comments
- **Issues**: Report bugs and request features via GitHub Issues
- **Discussions**: Join our GitHub Discussions for community support

## 🗺️ Roadmap

- [ ] Mobile application (React Native/Flutter)
- [ ] Advanced matching algorithms with ML
- [ ] Video calling integration
- [ ] Social media integration
- [ ] Advanced analytics dashboard
- [ ] Push notifications
- [ ] Multi-language support

## 🙏 Acknowledgments

- Bootstrap team for the UI framework
- SignalR team for real-time communication
- Entity Framework team for data access
- Font Awesome for icons
- The open-source community

---

**Built with ❤️ using ASP.NET Core**
# Proyecto de Telemetría en .NET

Demo de implementación de tecnologías de telemetría y observabilidad en una aplicación .NET utilizando Jaeger, Prometheus y Grafana.

## 🎯 Objetivo

Este proyecto demuestra cómo integrar y configurar herramientas de observabilidad para monitorear el rendimiento, trazas distribuidas y métricas de una aplicación .NET.

## 🛠️ Tecnologías Utilizadas

- **.NET** - Framework de la aplicación
- **Jaeger** - Trazabilidad distribuida (distributed tracing)
- **Prometheus** - Recolección de métricas
- **Grafana** - Visualización de métricas y dashboards

## 📋 Requisitos Previos

- .NET 6.0 o superior
- Docker y Docker Compose
- Visual Studio o Visual Studio Code

## 🚀 Instalación y Configuración

### 1. Clonar el repositorio

```bash
git clone [url-del-repositorio]
cd [nombre-del-proyecto]
```

### 2. Levantar los servicios con Docker Compose

```bash
docker-compose up -d
```

Esto iniciará:
- **Jaeger UI**: http://localhost:16686
- **Prometheus**: http://localhost:9090
- **Grafana**: http://localhost:3000

### 3. Ejecutar la aplicación .NET

```bash
dotnet restore
dotnet run
```

## 📊 Acceso a las Herramientas

| Herramienta | URL | Credenciales |
|-------------|-----|--------------|
| Jaeger UI | http://localhost:16686 | - |
| Prometheus | http://localhost:9090 | - |
| Grafana | http://localhost:3000 | admin/admin |

## 🔍 ¿Qué hace cada herramienta?

### Jaeger
- Rastrea las peticiones a través de los servicios
- Permite visualizar el flujo completo de una operación
- Ayuda a identificar cuellos de botella

### Prometheus
- Recolecta métricas en tiempo real
- Almacena series temporales
- Permite consultas con PromQL

### Grafana
- Visualiza las métricas de Prometheus
- Crea dashboards personalizados
- Configura alertas

## 📝 Uso Básico

1. **Generar tráfico**: Realiza peticiones a tu aplicación .NET
2. **Ver trazas en Jaeger**: Abre Jaeger UI y selecciona tu servicio
3. **Consultar métricas en Prometheus**: Explora las métricas disponibles
4. **Visualizar en Grafana**: Importa dashboards o crea los tuyos

## 🔧 Configuración

### Paquetes NuGet necesarios

```bash
dotnet add package OpenTelemetry.Exporter.Jaeger
dotnet add package OpenTelemetry.Instrumentation.AspNetCore
dotnet add package prometheus-net.AspNetCore
```

## 📚 Recursos Adicionales

- [Documentación de OpenTelemetry](https://opentelemetry.io/docs/)
- [Jaeger Documentation](https://www.jaegertracing.io/docs/)
- [Prometheus Documentation](https://prometheus.io/docs/)
- [Grafana Documentation](https://grafana.com/docs/)

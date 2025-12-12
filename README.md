# GesPodcast - платформа для создания и управления подкастами

## Описание проекта

Платформа предоставляет комплексное решение для создания, редактирования, публикации и управления подкастами. Система автоматизирует ключевые этапы подкаст-производства: от записи и постобработки аудио до публикации на платформах и анализа аудитории.

## Архитектура

Проект построен на основе **Clean Architecture** и разделён на три основных слоя:

### 1. PodcastPlatform.Core (Ядро)
- **Модели (Entities)**: User, Podcast, Episode, AudioFile, Subscription
- **Интерфейсы**: IRepository<T>, IAudioService, IPublicationService
- **Enums**: UserRole, EpisodeStatus, SubscriptionStatus
- **Не зависит** от других слоёв

### 2. PodcastPlatform.Infrastructure (Инфраструктура)
- **Data**: PodcastDbContext (Entity Framework Core)
- **Repositories**: UserRepository, PodcastRepository, EpisodeRepository
- **Services**: 
  - NAudioService - работа с аудио (NAudio)
  - FileStorageService - управление файлами
  - PublicationService - публикация на платформы
- **Зависит** только от Core

### 3. PodcastPlatform.WPF (Presentation)
- **Views**: MainWindow, AudioEditorView, EpisodeListView, DashboardView
- **ViewModels**: MainViewModel, AudioEditorViewModel, EpisodeListViewModel
- **Converters**: DurationConverter, StatusColorConverter, FileSizeConverter
- **Utilities**: RelayCommand, ViewModelBase
- **Зависит** от Core и Infrastructure

## Применённые паттерны проектирования

### Архитектурные паттерны
- **MVVM** (Model-View-ViewModel) - разделение UI и бизнес-логики
- **Repository** - абстракция доступа к данным
- **Unit of Work** - координация операций с БД (через DbContext)
- **Dependency Injection** - инверсия зависимостей

### Поведенческие паттерны
- **Command** - инкапсуляция команд UI (RelayCommand)
- **Strategy** - взаимозаменяемые алгоритмы публикации (IPlatformPublisher)
- **Observer** - INotifyPropertyChanged для привязки данных

### Структурные паттерны
- **Adapter** - адаптация NAudio под IAudioService
- **Facade** - упрощённый интерфейс для FileStorageService

## Технологический стек

- **Язык**: C# 12 / .NET 8.0
- **UI Framework**: WPF (Windows Presentation Foundation)
- **БД**: PostgreSQL + Entity Framework Core 8.0
- **Аудио**: NAudio 2.2.1
- **Паттерны**: SOLID, Clean Architecture, MVVM


## Установка и запуск

### Предварительные требования
- .NET 8.0 SDK
- PostgreSQL 14+
- Visual Studio 2022 или Rider
- Микрофон (для записи)

### Шаги установки

1. **Клонировать репозиторий**
```bash
git clone https://github.com/MrZetYT/GesPodcast
cd GesPodcast
```

2. **Настроить PostgreSQL**
```sql
CREATE DATABASE podcast_platform;
CREATE USER podcast_user WITH PASSWORD 'your_password';
GRANT ALL PRIVILEGES ON DATABASE podcast_platform TO podcast_user;
```

3. **Обновить строку подключения**

В файле `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=podcast_platform;Username=podcast_user;Password=your_password"
  }
}
```

4. **Применить миграции**
```bash
cd PodcastPlatform.Infrastructure
dotnet ef database update
```

5. **Запустить приложение**
```bash
cd ../PodcastPlatform.WPF
dotnet run
```

## Авторы

**Gesman Nikita**

## Лицензия

Проект создан в образовательных целях.
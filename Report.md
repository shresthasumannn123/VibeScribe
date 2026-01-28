# VibeScribe - Project Report

**Module Code:** CS6004NP  
**Module Title:** Application Development  
**Student Name:** [Your Name]  
**Student ID:** [Your ID]  

## 1. Project Overview
VibeScribe is a modern, secure, and feature-rich desktop journaling application designed to help users modernize their personal journaling process. Built with .NET MAUI Blazor Hybrid, it combines the power of native desktop performance with the flexibility and aesthetics of modern web technologies. The application allows users to record daily entries, track moods, organize thoughts with tags, and gain insights through analytics, all within a secure and beautiful interface.

## 2. Features & Functionalities

### 2.1 Journal Entry Management
- **Daily Entries:** Users can create one journal entry per day, ensuring a consistent habit.
- **Rich Text/Markdown:** The editor supports Markdown for rich text formatting.
- **CRUD Operations:** Full support for Creating, Reading, Updating, and Deleting entries.
- **Timestamps:** Automatic tracking of creation and update times.

### 2.2 Mood Tracking
- **Primary Mood:** Users must select a primary mood for each entry.
- **Secondary Moods:** Up to two additional moods can be selected to capture complex emotions.
- **Categorization:** Moods are categorized into Positive, Neutral, and Negative for analytics.

### 2.3 Tagging System
- **Pre-built Tags:** A comprehensive list of tags (Work, Family, Travel, etc.) is provided.
- **Custom Tags:** Users can create their own tags on the fly.

### 2.4 Navigation & Views
- **Dashboard:** A welcoming home screen showing current streak, today's entry snippet, and mood overview.
- **Calendar View:** A visual calendar to browse entries by date.
- **List View:** A paginated list of entries with search and filter capabilities.

### 2.5 Analytics
- **Streak Tracking:** Tracks current and longest daily journaling streaks.
- **Mood Distribution:** Visual representation of mood patterns over time.
- **Tag Usage:** Insights into the most frequently used tags.

### 2.6 Security & Privacy
- **PIN Protection:** Users can set a 4-digit PIN to lock the application, ensuring privacy.
- **Local Storage:** All data is stored locally in an SQLite database, ensuring data sovereignty.

### 2.7 Customization
- **Theme Support:** Toggle between Light and Dark modes for a personalized experience.

## 3. Technical Implementation

### 3.1 Architecture
The project follows a clean architecture using .NET MAUI Blazor Hybrid:
- **Models:** Defines the data structure (JournalEntry, Mood, Tag).
- **Data:** Uses `sqlite-net-pcl` for robust local data persistence.
- **Services:** `DatabaseService` handles data operations; `SecurityService` manages authentication.
- **UI:** Blazor components provide a responsive and interactive user interface.

### 3.2 Design System
A custom design system was implemented using Vanilla CSS, featuring:
- **Glassmorphism:** Modern, translucent UI elements.
- **CSS Variables:** Efficient theming (Light/Dark).
- **Responsive Grid:** Adapts to different window sizes.

## 4. Proof of Work
- **Repository:** The complete source code is available in the project folder.
- **Database:** `VibeScribe.db3` is generated in the local app data folder.
- **Screenshots:** (Please add screenshots of the running application here)

## 5. Conclusion
VibeScribe successfully meets the requirements of a modern journaling application. It provides a seamless user experience through its polished interface and robust feature set. Future developments could include cloud sync, advanced export options (PDF generation), and AI-driven sentiment analysis.

# 📰 NewsAppByGroup7

A simple ASP.NET Core MVC web application that fetches and displays **live business news headlines** using the [NewsAPI](https://newsapi.org/) service.

## 📸 Project Preview

### 🏠 Home Page
![Home Page](HomePage.png)

### 📰 News Page
![News Page](NewsPage.png)

This project demonstrates the use of:
- ASP.NET Core MVC architecture
- External REST API integration
- HttpClient for API calls
- JSON deserialization
- Razor views for UI rendering
- Clean separation using Models, Views, and Controllers (MVC pattern)

---

## 🚀 Features

- Fetches real-time **top business headlines (US)**
- Displays:
  - News Source
  - Title
  - Read More link
- Clean and responsive UI using Bootstrap
- Scrollable and card-based layout
- Simple landing page with navigation to news feed

---

## 🏗️ Tech Stack

- ASP.NET Core MVC (.NET 6/7/8)
- C#
- HTML5 / CSS3
- Bootstrap 5
- NewsAPI (REST API)
- System.Text.Json

---

## 📡 API Used

This project uses the NewsAPI endpoint:
https://newsapi.org/v2/top-headlines?country=us&category=business&apiKey=YOUR_API_KEY


### 📌 Response Fields Used:
- `source.name`
- `title`
- `url`

---

## ⚠️ Important Disclaimer (API Key)

For demonstration purposes, the API key may be **hardcoded in the controller during development/testing**.

However, in real-world production scenarios:
- API keys should **never be hardcoded**
- They should be stored securely using:
  - Environment variables
  - User Secrets (for development)
  - Azure Key Vault / AWS Secrets Manager

### 🔒 GitHub Note:
In this repository, the API key has been **removed for security reasons**.

👉 If you want to run this project locally, please:
1. Get your own API key from https://newsapi.org/
2. Replace it in the controller where required

---

## 📁 Project Structure

```

Controllers/
└── NewsController.cs
└── HomeController.cs

Models/
├── NewsResponse.cs
├── Article.cs
├── Source.cs
└── NewsViewModel.cs

Views/
├── Home/
│   └── Index.cshtml
└── News/
└── Index.cshtml
```


🧠 Architecture

This project follows the MVC (Model-View-Controller) pattern:

Model → Represents API data structure and ViewModel
View → Razor pages for UI rendering
Controller → Handles API calls and data processing
👨‍👩‍👧‍👦 Team Members
Prince Praveen
Harshitha Neerudu
Lakshmi Narasimha Koushik Devalapalli
Sushma Swaraj Padala


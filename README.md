# GamingClubApp

## Opis projektu

GamingClubApp to aplikacja webowa stworzona w ASP.NET Core MVC (.NET 7.0) służąca do zarządzania klubem gamingowym.

System umożliwia rezerwację komputerów i pokoi, zarządzanie użytkownikami, publikowanie newsów oraz generowanie potwierdzeń rezerwacji w formacie PDF.

---

## Wykorzystane technologie i biblioteki

## Framework
- ASP.NET Core MVC 7.0 (`Microsoft.NET.Sdk.Web`)
- .NET 7.0

---

## Baza danych i ORM
- Microsoft.EntityFrameworkCore.SqlServer **7.0.0**
- Microsoft.EntityFrameworkCore.Tools **7.0.20**

---

## Identity (autoryzacja i użytkownicy)
- Microsoft.AspNetCore.Identity.EntityFrameworkCore **7.0.0**
- Microsoft.AspNetCore.Identity.UI **7.0.0**

---

## Generowanie PDF
- QuestPDF **2026.5.0**

---

## Narzędzia developerskie
- Microsoft.VisualStudio.Web.CodeGeneration.Design **7.0.12**

---

## Frontend
- Bootstrap (UI framework)
- HTML5 / CSS3
- JavaScript
- Razor Views

---

## Wymagania systemowe

- .NET SDK 7.0
- SQL Server (LocalDB lub pełny SQL Server)
- Visual Studio 2022 lub nowszy

---

## Instalacja i konfiguracja projektu

## 1. Klonowanie repozytorium

```bash
git clone https://github.com/RomanSayenko/Saienko_.NET_Projekt
dotnet restore
dotnet ef database update
dotnet run

---

##UWAGA!

- W AdminController zrobić na początku //[Authorize(Roles = "Admin")]

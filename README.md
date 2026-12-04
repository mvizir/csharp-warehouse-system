# Warehouse ERP — System zarządzania magazynem i sprzedażą

**Status:** W trakcie realizacji (projekt zaliczeniowy na uczelni)

## Opis projektu
Aplikacja desktopowa typu ERP stworzona w języku C# (XAML) z wykorzystaniem wzorca architektonicznego MVVM oraz relacyjnej bazy danych SQL Server. System służy do obsługi katalogu produktów, ewidencji kontrahentów B2B/detalicznych oraz zarządzania procesami magazynowo-sprzedażowymi.

## Funkcjonalności

### Zrealizowane:
- [x] Architektura oparta o wzorzec MVVM (`Models`, `Views`, `ViewModels`) oraz integracja z SQL Server przez Entity Framework Core (`WarehouseManagementContext`)
- [x] **Moduł produktów (`New Product`, `All Products`):** dodawanie towarów z obsługą kodów SKU, kategorii, marek, ceny bazowej, marży oraz stawek VAT, a także przeglądanie listy, odświeżanie widoku i usuwanie wybranych pozycji
- [x] **Moduł klientów (`New Customer`, `All Customers`):** rejestracja kontrahentów (kod klienta, numer NIP, status konta, segment B2B/Retail, adres dostawy), przeglądanie bazy oraz usuwanie rekordów
- [x] Skrypt struktury relacyjnej bazy danych SQL (`sqlcode.sql.txt`)

### Planowane:
- [ ] Refaktoryzacja kodu i wdrożenie warstwy obiektów **DTO** (Data Transfer Objects)
- [ ] Dalsze ulepszenie interfejsu użytkownika (UI/UX) oraz walidacji formularzy
- [ ] Obsługa stanów magazynowych z podziałem na konkretne magazyny
- [ ] Moduł zamówień, wystawiania faktur sprzedażowych oraz zarządzania dostawcami

## Technologie
* C# / .NET (XAML)
* Wzorzec architektoniczny MVVM
* Entity Framework Core
* Microsoft SQL Server

## Uruchomienie lokalne

1. Sklonuj repozytorium:
```bash
git clone https://github.com/mvizir/csharp-warehouse-system.git
```

2. Utwórz bazę danych w **SQL Server** na podstawie pliku `sqlcode.sql.txt` i zaktualizuj ciąg połączenia (*Connection String*) w `WarehouseManagementContext.cs`.

3. Otwórz plik rozwiązania `DesktopDevelopment.sln` w **Visual Studio 2022** i uruchom projekt klawiszem `F5`.

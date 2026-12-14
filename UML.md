# Диаграммы (PlantUML)
## Классы
```plantuml
@startuml
class Movie {
 Id : int
 Title : string
 Genre : string
 Duration : int
 PosterUrl : string?
}
class Session {
 Id : int
 MovieId : int
 StartsAt : DateTime
 Price : int
}
class Booking {
 Id : int
 SessionId : int
 Seat : int
 Total : int
}
Movie "1" -- "0..*" Session
Session "1" -- "0..*" Booking
@enduml
```
## Использование
```plantuml
@startuml
actor Посетитель
actor Администратор
Посетитель --> (Просмотр афиши)
Посетитель --> (Выбор сеанса)
Посетитель --> (Бронирование места)
Администратор --> (CRUD фильмов)
Администратор --> (CRUD сеансов)
Администратор --> (CRUD бронирований)
@enduml
```
## Деятельность
```plantuml
@startuml
start
:Загрузить афишу;
:Выбрать сеанс;
:Выбрать места;
:Отправить запрос API;
if (Место свободно?) then (да)
:Сохранить бронь;
else (нет)
:Сообщить о конфликте;
endif
stop
@enduml
```
## Возможности (компоненты)
```plantuml
@startuml
[Blazor Front] --> [Web API]
[Web API] --> [Repository]
[Repository] --> [Entity Framework Core]
[Entity Framework Core] --> database SQLite
[Repository] --> [Domain]
@enduml
```

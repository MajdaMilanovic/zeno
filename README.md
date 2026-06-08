Zenno – Microservice Reservation System
📌 Opis projekta

Zenno je mikroservisna aplikacija za upravljanje rezervacijama.

Sistem se sastoji od:

API servisa (ASP.NET Core Web API)
Worker servisa (RabbitMQ consumer za asinhrono procesiranje)
RabbitMQ (message broker)
SQL Server (baza podataka)
🔄 Glavni tok:
Korisnik napravi rezervaciju preko API-ja
API šalje poruku u RabbitMQ
Worker servis preuzima poruku i obrađuje je
🧱 Arhitektura
ASP.NET Core 8
Entity Framework Core
SQL Server (Docker)
RabbitMQ (Docker)
Docker Compose (orchestracija)
🚀 Pokretanje projekta

1. Klonirati repozitorij
   git clone https://github.com/your-repo/zenno.git
   cd zenno
2. Pokrenuti Docker
   docker compose up --build
3. Pristup aplikaciji

API:
http://localhost:5000

Swagger:
http://localhost:5000/swagger

RabbitMQ UI:
http://localhost:15672

Login:

username: guest
password: guest
🔐 Test korisnici
Admin
email: admin@zenno.com
password: Admin123!
📦 Konfiguracija

Konfiguracija se nalazi u:

appsettings.json
environment varijablama (Docker)

Primjeri:

"ConnectionStrings": {
"DefaultConnection": "Server=zenno-sql,1433;Database=ZennoDb;User Id=sa;Password=YourStrong!Pass123;"
}
"RabbitMQ": {
"Host": "zenno-rabbit"
}
🔁 Mikroservisna komunikacija

API koristi RabbitMQ publisher:

Queue: reservations

Worker servis:

subscriba se na queue
obrađuje poruke asinhrono
🧪 Testiranje
Pokrenuti aplikaciju
Otvoriti Swagger
Pozvati endpoint za kreiranje rezervacije
Provjeriti logove worker servisa

Očekivani output:

Reservation received: {...}
⚙️ Tehničke napomene
Worker servis je odvojen container (microservice requirement)
Konfiguracija nije hardkodirana
Koristi se Docker za deployment
RabbitMQ omogućava skalabilnost
📁 Struktura projekta
Zenno/
├── Zenno.Api/
├── Zenno.Worker/
├── docker-compose.yml
└── Zenno.sln
🧠 Autor

Student – Razvoj softvera II

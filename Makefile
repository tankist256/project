PROJECT=projectmy
CONFIG=Debug
RUNTIME=linux-x64

.PHONY: help restore build run clean tool tool-local migrations-add db-update db-reset publish

help:
	@echo "Targets:"
	@echo "  make restore           - restore NuGet packages"
	@echo "  make build             - build project"
	@echo "  make run               - run app"
	@echo "  make clean             - clean bin/obj"
	@echo "  make tool              - install dotnet-ef globally"
	@echo "  make tool-local        - create local tool manifest and install dotnet-ef"
	@echo "  make migrations-add NAME=InitialCreate - add migration"
	@echo "  make db-update         - apply migrations"
	@echo "  make db-reset          - delete local sqlite db"
	@echo "  make publish           - publish for linux-x64"

restore:
	dotnet restore

build:
	dotnet build -c $(CONFIG)

run:
	dotnet run -c $(CONFIG)

clean:
	dotnet clean
	find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

tool:
	dotnet tool install --global dotnet-ef || dotnet tool update --global dotnet-ef

tool-local:
	dotnet new tool-manifest || true
	dotnet tool install dotnet-ef || dotnet tool update dotnet-ef
	dotnet tool restore

migrations-add:
	@test -n "$(NAME)" || (echo "Usage: make migrations-add NAME=InitialCreate" && exit 1)
	dotnet ef migrations add $(NAME)

db-update:
	dotnet ef database update

db-reset:
	rm -f incident_analyzer.db

publish:
	dotnet publish -c Release -r $(RUNTIME) --self-contained false
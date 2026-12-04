:::writing{variant=“document” title=“README.md” id=“58321”}
StudentManagement

Жоба туралы

StudentManagement — студенттерді басқаруға арналған ASP.NET Core MVC веб-қосымшасы.

Негізгі мүмкіндіктері
	•	Студенттер тізімін көрсету.
	•	Аты, тегі және мамандығы бойынша іздеу.
	•	Студенттерді беттерге бөлу (әр бетте 5 студент).
	•	Профильге сурет жүктеу.
	•	Тек JPG, JPEG және PNG форматтарын қабылдау.
	•	Файл өлшемін 2 МБ-қа дейін шектеу.

Қолданылған технологиялар
	•	C#
	•	ASP.NET Core MVC
	•	Entity Framework Core
	•	HTML
	•	CSS

Жобаны іске қосу
Терминалда келесі командаларды орындаңыз:
dotnet restore
dotnet ef database update
dotnet run
Миграцияларды қолдану
Деректер базасын жаңарту:
dotnet ef database update
Жаңа миграция жасау:
dotnet ef migrations add MigrationName
Қорытынды

Жоба барысында студенттерді басқару, іздеу, пагинация және қауіпсіз файл жүктеу функциялары жүзеге асырылды.
:::
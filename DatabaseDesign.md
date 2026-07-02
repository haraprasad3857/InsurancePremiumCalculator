# Database Design

## Members

| Column          | Data Type     |      Description         |
|-----------------|---------------|--------------------------|
| MemberId        | int (PK)      | Unique member identifier |
| Name            | nvarchar(100) | Member name              |
| DateOfBirth     | date          | Date of birth            |
| AgeNextBirthday | int           | Age next birthday        |
| OccupationId    | int (FK)      | Reference to Occupation  |
| DeathSumInsured | decimal(18,2) | Death cover amount       |
| MonthlyPremium  | decimal(18,2) | Calculated premium       |
| CreatedDate     | datetime      | Record creation date     |

---

## Occupations

| Column       | Data Type     |        Description           |
|--------------|---------------|------------------------------|
| OccupationId | int (PK)      | Unique occupation identifier |
| Name         | nvarchar(100) | Occupation name              |
| Rating       | nvarchar(50)  | Occupation rating            |
| Factor       | decimal(10,2) | Premium factor               |

---

## Relationship

- One **Occupation** can be associated with many **Members**.
- Each **Member** has one **Occupation**.

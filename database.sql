CREATE DATABASE MyShop330683525


CREATE TABLE Category
(
CategoryID  smallint identity(100,5) primary key,
CategoryName varchar(100)  unique not null
)



CREATE TABLE Products
(
ProductsID  smallint identity(1,1) primary key,
CategoryID  smallint references Category not null,
ProductsName varchar(100)  unique not null ,
ProductsDescreption varchar(200) ,
price float not null check (price>0),
imgUrl varchar(200)  unique
)
select * from Category
INSERT INTO Category
VALUES ('books')
select *from Products
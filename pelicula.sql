create database crud
use crud


create table pelicula 
(
id int identity(1,1) primary key,
nombre varchar (100) not null,
director varchar (100) not null,
fechaLanzamiento date
)

select *from pelicula

insert into pelicula values 
('sharknado 3','silveste estalon','2025-5-5'),
('el gato sin botas','superman','2030-7-15'),
('la era sin hielo','roberth martinez','2020-4-10'),
('el enanito y sus 11 cenicientas','joseph gonzales','1990-12-10'),
('winnie poo','angustino felipino','2025-5-5')

delete from pelicula
drop table pelicula
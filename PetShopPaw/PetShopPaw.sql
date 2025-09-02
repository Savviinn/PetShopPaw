create schema if not exists pet_shop_paw;
use pet_shop_paw;

create table if not exists product(
	id int unsigned auto_increment unique primary key,
    name varchar(100) not null,
    description text,
    price decimal(10, 2) unsigned not null,
    stock int unsigned default 0,
    userID int unsigned not null,
    foreign key (userID) references user(id) on delete cascade on update cascade
);

create table if not exists user (
	id int unsigned auto_increment unique primary key,
    login varchar(100) unique not null,
    password varchar(64) not null
);

create table if not exists admin (
	id int unsigned auto_increment unique primary key,
    userID int unsigned unique not null,
    foreign key (userID) references user(id) on delete cascade on update cascade    
);
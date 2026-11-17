-- 00_database.sql: tao role ung dung va database (chay bang tai khoan quan tri, vi du postgres)
-- Doi mat khau truoc khi chay. Khong dung tai khoan postgres cho ung dung.

-- 1) Role cho ung dung (quyen toi thieu)
-- CREATE ROLE stm_app LOGIN PASSWORD 'DOI_MAT_KHAU';

-- 2) Database: UTF8, ICU tieng Viet (can PostgreSQL 15 tro len).
--    LC_COLLATE/LC_CTYPE dat 'C' chi de thoa dieu kien cu phap; so sanh/sap xep dung ICU.
-- CREATE DATABASE dbstmanninh
--     TEMPLATE template0
--     ENCODING 'UTF8'
--     LOCALE_PROVIDER icu
--     ICU_LOCALE 'vi-VN'
--     LC_COLLATE 'C'
--     LC_CTYPE 'C'
--     OWNER stm_app;

-- Luu y: SQL Server dang dung collation SQL_Latin1_General_CP1_CI_AS (khong phan biet hoa/thuong).
-- PostgreSQL co phan biet hoa/thuong: cac cau tim kiem/dang nhap phai dung ILIKE hoac lower(...).

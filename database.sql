-- MySQL dump 10.13  Distrib 8.0.19, for Win64 (x86_64)
--
-- Host: localhost    Database: chempionship_db
-- ------------------------------------------------------
-- Server version	9.5.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
SET @MYSQLDUMP_TEMP_LOG_BIN = @@SESSION.SQL_LOG_BIN;
SET @@SESSION.SQL_LOG_BIN= 0;

--
-- GTID state at the beginning of the backup 
--

SET @@GLOBAL.GTID_PURGED=/*!80000 '+'*/ 'e47aa09d-afe1-11f0-b2db-025084af02eb:1-3884';

--
-- Table structure for table `brigades`
--

DROP TABLE IF EXISTS `brigades`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `brigades` (
  `id` int NOT NULL AUTO_INCREMENT,
  `code` varchar(100) NOT NULL,
  `title` varchar(100) NOT NULL,
  `specialization` varchar(100) NOT NULL,
  `is_mobile` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`),
  UNIQUE KEY `brigades_code_unique` (`code`),
  UNIQUE KEY `brigades_title_unique` (`title`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `brigades`
--

LOCK TABLES `brigades` WRITE;
/*!40000 ALTER TABLE `brigades` DISABLE KEYS */;
INSERT INTO `brigades` VALUES (1,'BR-01','Бригада №1','Механики-ремонтники',0),(2,'BR-02','Бригада №2','Электрики-сварщики',0),(3,'BR-03','Бригада №3','Электромонтёры-схемщики',0);
/*!40000 ALTER TABLE `brigades` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipment_status_histories`
--

DROP TABLE IF EXISTS `equipment_status_histories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipment_status_histories` (
  `id` int NOT NULL AUTO_INCREMENT,
  `id_equipment` int NOT NULL,
  `old_status` enum('в работе','в простое','в ремонте','выведено из эксплуатации') DEFAULT NULL,
  `new_status` enum('в работе','в простое','в ремонте','выведено из эксплуатации') NOT NULL,
  `update_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `id_user` int NOT NULL,
  `id_order` int DEFAULT NULL,
  `reason` text,
  PRIMARY KEY (`id`),
  KEY `equipment_status_histories_users_FK` (`id_user`),
  KEY `equipment_status_histories_equipments_FK` (`id_equipment`),
  KEY `equipment_status_histories_work_orders_FK` (`id_order`),
  CONSTRAINT `equipment_status_histories_equipments_FK` FOREIGN KEY (`id_equipment`) REFERENCES `equipments` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `equipment_status_histories_users_FK` FOREIGN KEY (`id_user`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `equipment_status_histories_work_orders_FK` FOREIGN KEY (`id_order`) REFERENCES `work_orders` (`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipment_status_histories`
--

LOCK TABLES `equipment_status_histories` WRITE;
/*!40000 ALTER TABLE `equipment_status_histories` DISABLE KEYS */;
/*!40000 ALTER TABLE `equipment_status_histories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipments`
--

DROP TABLE IF EXISTS `equipments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipments` (
  `id` int NOT NULL AUTO_INCREMENT,
  `inventory_number` varchar(100) NOT NULL,
  `title` varchar(100) NOT NULL,
  `model` varchar(100) NOT NULL,
  `serial_number` varchar(100) DEFAULT NULL,
  `commission_date` date NOT NULL,
  `operation_start_date` date NOT NULL,
  `decommission_date` date DEFAULT NULL,
  `status` enum('в работе','в простое','в ремонте','выведено из эксплуатации') NOT NULL DEFAULT 'в работе',
  `manufacturer` varchar(100) DEFAULT NULL,
  `warranty_period` date DEFAULT NULL,
  `passport_url` varchar(500) DEFAULT NULL,
  `id_work` int NOT NULL,
  `created_date` datetime DEFAULT NULL,
  `created_by` int DEFAULT NULL,
  `update_date` datetime DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  `update_by` int DEFAULT NULL,
  `is_delete` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`),
  UNIQUE KEY `equipments_unique` (`inventory_number`),
  KEY `equipments_workshops_FK` (`id_work`),
  KEY `equipments_users_FK` (`created_by`),
  KEY `equipments_users_FK_1` (`update_by`),
  CONSTRAINT `equipments_users_FK` FOREIGN KEY (`created_by`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `equipments_users_FK_1` FOREIGN KEY (`update_by`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `equipments_workshops_FK` FOREIGN KEY (`id_work`) REFERENCES `workshops` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `chk_equipments_dates` CHECK (((`commission_date` <= `operation_start_date`) and ((`decommission_date` is null) or (`decommission_date` > `commission_date`))))
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipments`
--

LOCK TABLES `equipments` WRITE;
/*!40000 ALTER TABLE `equipments` DISABLE KEYS */;
INSERT INTO `equipments` VALUES (1,'EQ-001','Токарно-винторезный станок','16К20',NULL,'2018-03-15','2018-03-15',NULL,'в работе',NULL,NULL,NULL,1,NULL,NULL,NULL,NULL,0),(2,'EQ-002','Вертикально-фрезерный станок','6Р13Ф3',NULL,'2019-07-20','2019-07-20',NULL,'в работе',NULL,NULL,NULL,1,NULL,NULL,NULL,NULL,0),(3,'EQ-003','Горизонтально-расточной станок','2М614',NULL,'2017-11-10','2017-11-10',NULL,'в работе',NULL,NULL,NULL,1,NULL,NULL,NULL,NULL,0),(4,'EQ-004','Круглошлифовальный станок','3У131М',NULL,'2020-04-05','2020-04-05',NULL,'в работе',NULL,NULL,NULL,1,NULL,NULL,NULL,NULL,0),(5,'EQ-005','Координатно-расточной станок','2Е450',NULL,'2016-09-12','2016-09-12',NULL,'в ремонте',NULL,NULL,NULL,1,NULL,NULL,NULL,NULL,0),(6,'EQ-006','Сварочный автомат','АДФ-1000',NULL,'2019-02-02','2019-02-02',NULL,'в работе',NULL,NULL,NULL,2,NULL,NULL,NULL,NULL,0),(7,'EQ-007','Полуавтомат сварочный','ПДГ-500',NULL,'2020-05-15','2020-05-15',NULL,'в работе',NULL,NULL,NULL,2,NULL,NULL,NULL,NULL,0),(8,'EQ-008','Печь муфельная','СНОЛ-1,6.2,5.2,5/9',NULL,'2018-08-10','2018-08-10',NULL,'в работе',NULL,NULL,NULL,2,NULL,NULL,NULL,NULL,0),(9,'EQ-009','Установка ТВЧ-закалки','УЗТ-100',NULL,'2017-11-20','2017-11-20',NULL,'в простое',NULL,NULL,NULL,2,NULL,NULL,NULL,NULL,0),(10,'EQ-010','Сварочный выпрямитель','ВДУ-506',NULL,'2021-09-05','2021-09-05',NULL,'в работе',NULL,NULL,NULL,2,NULL,NULL,NULL,NULL,0),(11,'EQ-011','Трансформатор силовой','ТМ-400/10',NULL,'2016-01-15','2016-01-15',NULL,'в работе',NULL,NULL,NULL,3,NULL,NULL,NULL,NULL,0),(12,'EQ-012','Частотный преобразователь','АИР-132М4',NULL,'2019-08-20','2019-08-20',NULL,'в работе',NULL,NULL,NULL,3,NULL,NULL,NULL,NULL,0),(13,'EQ-013','Электродвигатель асинхронный','4А250М4У3',NULL,'2020-03-10','2020-03-10',NULL,'в работе',NULL,NULL,NULL,3,NULL,NULL,NULL,NULL,0),(14,'EQ-014','Высоковольтный вводной шкаф','ЯКНО-10',NULL,'2018-11-05','2018-11-05',NULL,'в ремонте',NULL,NULL,NULL,3,NULL,NULL,NULL,NULL,0),(15,'EQ-015','Система управления конвейером','SCADA-2000',NULL,'2021-12-12','2021-12-12',NULL,'в работе',NULL,NULL,NULL,3,NULL,NULL,NULL,NULL,0);
/*!40000 ALTER TABLE `equipments` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `Before_update_status` BEFORE UPDATE ON `equipments` FOR EACH ROW begin
	if old.status = 'выведено из эксплуатации' and new.status <> 'выведено из эксплуатации' then
		signal sqlstate '45000'
		set MESSAGE_TEXT = 'Ошибка: нельзя изменить статус оборудования, выведенного из эксплуатации';
	end if;
end */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `maintenance_schedules`
--

DROP TABLE IF EXISTS `maintenance_schedules`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `maintenance_schedules` (
  `id` int NOT NULL AUTO_INCREMENT,
  `id_equipment` int NOT NULL,
  `id_maintenance` int NOT NULL,
  `planned_date` date NOT NULL,
  `id_brigade` int DEFAULT NULL,
  `status` enum('запланировано','назначено','выполняется','выполнено','отменено','просрочено') NOT NULL DEFAULT 'запланировано',
  `is_delete` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`),
  KEY `maintenance_schedules_brigades_FK` (`id_brigade`),
  KEY `maintenance_schedules_equipments_FK` (`id_equipment`),
  KEY `maintenance_schedules_maintenance_types_FK` (`id_maintenance`),
  CONSTRAINT `maintenance_schedules_brigades_FK` FOREIGN KEY (`id_brigade`) REFERENCES `brigades` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `maintenance_schedules_equipments_FK` FOREIGN KEY (`id_equipment`) REFERENCES `equipments` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `maintenance_schedules_maintenance_types_FK` FOREIGN KEY (`id_maintenance`) REFERENCES `maintenance_types` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `maintenance_schedules`
--

LOCK TABLES `maintenance_schedules` WRITE;
/*!40000 ALTER TABLE `maintenance_schedules` DISABLE KEYS */;
INSERT INTO `maintenance_schedules` VALUES (1,1,2,'2027-01-20',1,'запланировано',0),(2,2,1,'2027-01-25',1,'запланировано',0),(3,6,1,'2027-02-05',2,'запланировано',0),(4,8,2,'2027-02-15',2,'запланировано',0),(5,1,1,'2027-03-10',1,'запланировано',0),(6,11,1,'2027-03-20',3,'запланировано',0),(7,13,2,'2027-03-25',3,'запланировано',0),(8,3,2,'2027-04-05',1,'запланировано',0),(9,10,1,'2027-04-15',2,'запланировано',0),(10,1,3,'2027-05-10',1,'запланировано',0),(11,8,1,'2027-05-20',2,'запланировано',0),(12,11,2,'2027-06-05',3,'запланировано',0),(13,2,2,'2027-07-10',1,'запланировано',0),(14,6,2,'2027-08-15',2,'запланировано',0),(15,1,1,'2027-09-10',1,'запланировано',0),(16,8,3,'2027-10-05',2,'запланировано',0),(17,11,3,'2027-11-10',3,'запланировано',0),(18,1,4,'2027-12-15',1,'запланировано',0);
/*!40000 ALTER TABLE `maintenance_schedules` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `maintenance_types`
--

DROP TABLE IF EXISTS `maintenance_types`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `maintenance_types` (
  `id` int NOT NULL AUTO_INCREMENT,
  `code` varchar(100) NOT NULL,
  `title` varchar(100) NOT NULL,
  `description` text,
  `interval_type` enum('дни','моточасы') DEFAULT NULL,
  `interval_value` int DEFAULT NULL,
  `planned_time` int DEFAULT NULL,
  `need_stop` tinyint(1) NOT NULL DEFAULT '1',
  `is_active` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id`),
  UNIQUE KEY `maintenance_types_code_unique` (`code`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `maintenance_types`
--

LOCK TABLES `maintenance_types` WRITE;
/*!40000 ALTER TABLE `maintenance_types` DISABLE KEYS */;
INSERT INTO `maintenance_types` VALUES (1,'TO-1','Ежемесячное ТО','Визуальный осмотр, проверка креплений, смазка, контроль температуры и вибрации, замена расходных материалов (фильтры, масло).','дни',30,NULL,1,1),(2,'TO-2','Квартальное ТО','Углублённая диагностика, замеры зазоров, проверка электрооборудования, замена быстроизнашивающихся деталей.','дни',90,NULL,1,1),(3,'TO-3','Полугодовое ТО','Полное ТО с частичной разборкой, дефектовка узлов, ремонт мелких неисправностей, калибровка.','дни',180,NULL,1,1),(4,'TO-4','Годовое ТО','Капитальное ТО с полной разборкой, заменой изношенных деталей, обновлением ПО (для станков с ЧПУ), испытаниями.','дни',365,NULL,1,1),(5,'TP','Текущий ремонт','Устранение внезапных отказов, замена вышедших из строя узлов и деталей, восстановление работоспособности (по факту отказа).',NULL,NULL,NULL,1,1),(6,'KR','Капитальный ремонт','Полное восстановление ресурса оборудования с заменой базовых деталей, модернизация, продление срока службы (по факту износа / решению главного инженера).',NULL,NULL,NULL,1,1);
/*!40000 ALTER TABLE `maintenance_types` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `material_writeoffs`
--

DROP TABLE IF EXISTS `material_writeoffs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `material_writeoffs` (
  `id` int NOT NULL AUTO_INCREMENT,
  `id_order` int NOT NULL,
  `id_material` int NOT NULL,
  `quantity` decimal(12,3) NOT NULL,
  `price` decimal(12,2) NOT NULL,
  `id_user` int NOT NULL,
  `writeoff_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `material_writeoffs_users_FK` (`id_user`),
  KEY `material_writeoffs_materials_FK` (`id_material`),
  KEY `material_writeoffs_work_orders_FK` (`id_order`),
  CONSTRAINT `material_writeoffs_materials_FK` FOREIGN KEY (`id_material`) REFERENCES `materials` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `material_writeoffs_users_FK` FOREIGN KEY (`id_user`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `material_writeoffs_work_orders_FK` FOREIGN KEY (`id_order`) REFERENCES `work_orders` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `chk_writeoff_qty` CHECK (((`quantity` > 0) and (`price` >= 0)))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `material_writeoffs`
--

LOCK TABLES `material_writeoffs` WRITE;
/*!40000 ALTER TABLE `material_writeoffs` DISABLE KEYS */;
/*!40000 ALTER TABLE `material_writeoffs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `materials`
--

DROP TABLE IF EXISTS `materials`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `materials` (
  `id` int NOT NULL AUTO_INCREMENT,
  `article` varchar(100) NOT NULL,
  `title` varchar(100) NOT NULL,
  `unit` varchar(50) NOT NULL,
  `stock_quantity` decimal(12,3) NOT NULL DEFAULT '0.000',
  `min_quantity` decimal(12,3) NOT NULL DEFAULT '0.000',
  `storage_location` varchar(100) NOT NULL,
  `price` decimal(12,2) DEFAULT NULL,
  `supplier` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `materials_article_unique` (`article`),
  CONSTRAINT `chk_materials_qty` CHECK (((`stock_quantity` >= 0) and (`min_quantity` >= 0) and (`price` >= 0)))
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `materials`
--

LOCK TABLES `materials` WRITE;
/*!40000 ALTER TABLE `materials` DISABLE KEYS */;
INSERT INTO `materials` VALUES (1,'М-001','Масло индустриальное И-20','л',200.000,50.000,'Склад №3',NULL,NULL),(2,'М-002','Смазка Литол-24','кг',80.000,20.000,'Склад №3',NULL,NULL),(3,'М-003','Фильтр масляный (16К20)','шт',15.000,5.000,'Склад №1',NULL,NULL),(4,'М-004','Ремень приводной (6Р13Ф3)','шт',10.000,3.000,'Склад №1',NULL,NULL),(5,'М-005','Подшипник 6-205','шт',50.000,15.000,'Склад №2',NULL,NULL),(6,'М-006','Электрод сварочный МР-3','кг',300.000,100.000,'Склад №4',NULL,NULL),(7,'М-007','Провод ПВС 3х2,5','м',500.000,100.000,'Склад №2',NULL,NULL),(8,'М-008','Термопара ТХК','шт',20.000,5.000,'Склад №2',NULL,NULL),(9,'М-009','Масло трансформаторное','л',150.000,50.000,'Склад №3',NULL,NULL),(10,'М-010','Изолента ПВХ','рул',30.000,10.000,'Склад №2',NULL,NULL);
/*!40000 ALTER TABLE `materials` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_status_logs`
--

DROP TABLE IF EXISTS `order_status_logs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_status_logs` (
  `id` int NOT NULL AUTO_INCREMENT,
  `id_order` int NOT NULL,
  `old_status` enum('создана','назначена','в работе','ожидает материалов','выполнена','закрыта','отменена') DEFAULT NULL,
  `new_status` enum('создана','назначена','в работе','ожидает материалов','выполнена','закрыта','отменена') NOT NULL,
  `id_user` int NOT NULL,
  `changed_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `comment` text,
  PRIMARY KEY (`id`),
  KEY `order_status_logs_users_FK` (`id_user`),
  KEY `order_status_logs_work_orders_FK` (`id_order`),
  CONSTRAINT `order_status_logs_users_FK` FOREIGN KEY (`id_user`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `order_status_logs_work_orders_FK` FOREIGN KEY (`id_order`) REFERENCES `work_orders` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_status_logs`
--

LOCK TABLES `order_status_logs` WRITE;
/*!40000 ALTER TABLE `order_status_logs` DISABLE KEYS */;
/*!40000 ALTER TABLE `order_status_logs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `id` int NOT NULL AUTO_INCREMENT,
  `title` varchar(100) NOT NULL,
  `description` text,
  PRIMARY KEY (`id`),
  UNIQUE KEY `roles_unique` (`title`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'администратор','Полный доступ ко всем разделам, справочникам, управлению пользователями и настройкам системы.'),(2,'инженер по ТОиР','Управление нормативами и справочником видов ТО, планирование графика ТО, просмотр всех заявок и оборудования без права списания материалов.'),(3,'мастер цеха','Управление оборудованием и заявками своего цеха, назначение бригад, списание материалов, закрытие заявок и цеховая отчётность.'),(4,'член ремонтной бригады','Просмотр заявок своей бригады в мобильном клиенте, отметка начала/завершения работ, фотофиксация и фиксация расхода материалов.'),(5,'руководитель','Стратегический доступ ко всем дашбордам, аналитике, отчётам, бюджетам и показателям по всем цехам (главный инженер, начальник РМС, начальник цеха).');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `standart_times`
--

DROP TABLE IF EXISTS `standart_times`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `standart_times` (
  `id` int NOT NULL AUTO_INCREMENT,
  `model` varchar(100) NOT NULL,
  `id_maintenance` int NOT NULL,
  `min_hour` int NOT NULL,
  `max_hour` int NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `standart_times_model_maint_unique` (`model`,`id_maintenance`),
  KEY `standart_times_maintenance_types_FK` (`id_maintenance`),
  CONSTRAINT `standart_times_maintenance_types_FK` FOREIGN KEY (`id_maintenance`) REFERENCES `maintenance_types` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `chk_standart_hours` CHECK (((`min_hour` > 0) and (`min_hour` <= `max_hour`)))
) ENGINE=InnoDB AUTO_INCREMENT=37 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `standart_times`
--

LOCK TABLES `standart_times` WRITE;
/*!40000 ALTER TABLE `standart_times` DISABLE KEYS */;
INSERT INTO `standart_times` VALUES (1,'Токарный станок (16К20)',1,4,4),(2,'Токарный станок (16К20)',2,8,8),(3,'Токарный станок (16К20)',3,16,16),(4,'Токарный станок (16К20)',4,32,32),(5,'Токарный станок (16К20)',5,8,24),(6,'Токарный станок (16К20)',6,120,120),(7,'Фрезерный станок (6Р13Ф3)',1,4,4),(8,'Фрезерный станок (6Р13Ф3)',2,8,8),(9,'Фрезерный станок (6Р13Ф3)',3,16,16),(10,'Фрезерный станок (6Р13Ф3)',4,32,32),(11,'Фрезерный станок (6Р13Ф3)',5,8,24),(12,'Фрезерный станок (6Р13Ф3)',6,120,120),(13,'Сварочный автомат (АДФ-1000)',1,3,3),(14,'Сварочный автомат (АДФ-1000)',2,6,6),(15,'Сварочный автомат (АДФ-1000)',3,12,12),(16,'Сварочный автомат (АДФ-1000)',4,24,24),(17,'Сварочный автомат (АДФ-1000)',5,6,16),(18,'Сварочный автомат (АДФ-1000)',6,80,80),(19,'Печь муфельная (СНОЛ)',1,2,2),(20,'Печь муфельная (СНОЛ)',2,5,5),(21,'Печь муфельная (СНОЛ)',3,10,10),(22,'Печь муфельная (СНОЛ)',4,20,20),(23,'Печь муфельная (СНОЛ)',5,4,12),(24,'Печь муфельная (СНОЛ)',6,60,60),(25,'Трансформатор (ТМ-400/10)',1,3,3),(26,'Трансформатор (ТМ-400/10)',2,6,6),(27,'Трансформатор (ТМ-400/10)',3,12,12),(28,'Трансформатор (ТМ-400/10)',4,24,24),(29,'Трансформатор (ТМ-400/10)',5,8,16),(30,'Трансформатор (ТМ-400/10)',6,72,72),(31,'Электродвигатель (4А250М4)',1,2,2),(32,'Электродвигатель (4А250М4)',2,4,4),(33,'Электродвигатель (4А250М4)',3,8,8),(34,'Электродвигатель (4А250М4)',4,16,16),(35,'Электродвигатель (4А250М4)',5,4,12),(36,'Электродвигатель (4А250М4)',6,48,48);
/*!40000 ALTER TABLE `standart_times` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `transaction_logs`
--

DROP TABLE IF EXISTS `transaction_logs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `transaction_logs` (
  `id` int NOT NULL AUTO_INCREMENT,
  `id_user` int NOT NULL,
  `entity_type` enum('заявка','оборудование','график_то','вид_то','материал','бригада','пользователь','цех') NOT NULL,
  `id_entity` int NOT NULL,
  `action_type` enum('создание','обновление','удаление','изменение статуса') NOT NULL,
  `old_value` text,
  `new_value` text,
  `created_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `transaction_logs_users_FK` (`id_user`),
  KEY `idx_transaction_entity` (`entity_type`,`id_entity`),
  CONSTRAINT `transaction_logs_users_FK` FOREIGN KEY (`id_user`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `transaction_logs`
--

LOCK TABLES `transaction_logs` WRITE;
/*!40000 ALTER TABLE `transaction_logs` DISABLE KEYS */;
/*!40000 ALTER TABLE `transaction_logs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `id` int NOT NULL AUTO_INCREMENT,
  `surname` varchar(100) NOT NULL,
  `name` varchar(100) NOT NULL,
  `patronymic` varchar(100) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `phone` varchar(100) DEFAULT NULL,
  `post` varchar(100) DEFAULT NULL,
  `register_date` datetime DEFAULT NULL,
  `id_role` int NOT NULL,
  `password` varchar(255) DEFAULT NULL,
  `id_work` int DEFAULT NULL,
  `id_brigade` int DEFAULT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id`),
  UNIQUE KEY `users_email_unique` (`email`),
  UNIQUE KEY `users_phone_unique` (`phone`),
  KEY `users_roles_FK` (`id_role`),
  KEY `users_brigades_FK` (`id_brigade`),
  KEY `users_workshops_FK` (`id_work`),
  CONSTRAINT `users_brigades_FK` FOREIGN KEY (`id_brigade`) REFERENCES `brigades` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `users_roles_FK` FOREIGN KEY (`id_role`) REFERENCES `roles` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `users_workshops_FK` FOREIGN KEY (`id_work`) REFERENCES `workshops` (`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Егоров','А.','А.',NULL,NULL,'Главный инженер',NULL,5,NULL,NULL,NULL,1),(2,'Громов','В.','В.',NULL,NULL,'Начальник РМС',NULL,5,NULL,NULL,NULL,1),(3,'Белов','И.','А.',NULL,NULL,'Инженер по ТОиР',NULL,2,NULL,NULL,NULL,1),(4,'Зайцев','П.','Н.',NULL,NULL,'Инженер по ТОиР',NULL,2,NULL,NULL,NULL,1),(5,'Смирнов','А.','В.',NULL,NULL,'Начальник цеха',NULL,5,NULL,1,NULL,1),(6,'Иванов','И.','И.',NULL,NULL,'Мастер цеха',NULL,3,NULL,1,NULL,1),(7,'Козлов','Д.','П.',NULL,NULL,'Начальник цеха',NULL,5,NULL,2,NULL,1),(8,'Петров','П.','П.',NULL,NULL,'Мастер цеха',NULL,3,NULL,2,NULL,1),(9,'Никифоров','С.','В.',NULL,NULL,'Начальник цеха',NULL,5,NULL,3,NULL,1),(10,'Сидоров','С.','С.',NULL,NULL,'Мастер цеха',NULL,3,NULL,3,NULL,1);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `work_brigades`
--

DROP TABLE IF EXISTS `work_brigades`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `work_brigades` (
  `id` int NOT NULL AUTO_INCREMENT,
  `id_work` int NOT NULL,
  `id_brigade` int NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `work_brigades_unique` (`id_work`,`id_brigade`),
  KEY `work_brigades_workshops_FK` (`id_work`),
  KEY `work_brigades_brigades_FK` (`id_brigade`),
  CONSTRAINT `work_brigades_brigades_FK` FOREIGN KEY (`id_brigade`) REFERENCES `brigades` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `work_brigades_workshops_FK` FOREIGN KEY (`id_work`) REFERENCES `workshops` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `work_brigades`
--

LOCK TABLES `work_brigades` WRITE;
/*!40000 ALTER TABLE `work_brigades` DISABLE KEYS */;
INSERT INTO `work_brigades` VALUES (1,1,1),(2,2,2),(3,3,3);
/*!40000 ALTER TABLE `work_brigades` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `work_orders`
--

DROP TABLE IF EXISTS `work_orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `work_orders` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_number` varchar(100) NOT NULL,
  `type` enum('плановая','аварийная','текущая') NOT NULL,
  `priority` enum('низкий','средний','высокий','критический') NOT NULL DEFAULT 'средний',
  `status` enum('создана','назначена','в работе','ожидает материалов','выполнена','закрыта','отменена') NOT NULL DEFAULT 'создана',
  `description` text NOT NULL,
  `reason` text,
  `id_equipment` int NOT NULL,
  `id_schedules` int DEFAULT NULL,
  `id_maintenance` int NOT NULL,
  `id_user` int NOT NULL,
  `id_brigade` int DEFAULT NULL,
  `created_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `planned_start_date` datetime DEFAULT NULL,
  `planned_end_date` datetime DEFAULT NULL,
  `fact_start_date` datetime DEFAULT NULL,
  `fact_end_date` datetime DEFAULT NULL,
  `report` text,
  `downtime` decimal(8,2) DEFAULT '0.00',
  PRIMARY KEY (`id`),
  UNIQUE KEY `work_orders_unique` (`order_number`),
  KEY `work_orders_equipments_FK` (`id_equipment`),
  KEY `work_orders_maintenance_schedules_FK` (`id_schedules`),
  KEY `work_orders_users_FK` (`id_user`),
  KEY `work_orders_maintenance_types_FK` (`id_maintenance`),
  KEY `work_orders_brigades_FK` (`id_brigade`),
  CONSTRAINT `work_orders_brigades_FK` FOREIGN KEY (`id_brigade`) REFERENCES `brigades` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `work_orders_equipments_FK` FOREIGN KEY (`id_equipment`) REFERENCES `equipments` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `work_orders_maintenance_schedules_FK` FOREIGN KEY (`id_schedules`) REFERENCES `maintenance_schedules` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `work_orders_maintenance_types_FK` FOREIGN KEY (`id_maintenance`) REFERENCES `maintenance_types` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `work_orders_users_FK` FOREIGN KEY (`id_user`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `chk_work_orders_dates` CHECK (((`planned_start_date` >= `created_date`) and (`planned_end_date` > `planned_start_date`) and ((`fact_start_date` is null) or (`fact_start_date` >= `created_date`)) and ((`fact_end_date` is null) or (`fact_start_date` is null) or (`fact_end_date` > `fact_start_date`))))
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `work_orders`
--

LOCK TABLES `work_orders` WRITE;
/*!40000 ALTER TABLE `work_orders` DISABLE KEYS */;
INSERT INTO `work_orders` VALUES (1,'Z-2027-0001','аварийная','высокий','назначена','При работе станка 16К20 оборвался ремень привода, заклинило шпиндель. Требуется замена ремня и ревизия шпинделя.','Износ ремня, превышение срока эксплуатации на 20%.',1,NULL,5,6,1,'2026-11-28 19:54:45',NULL,NULL,NULL,NULL,NULL,NULL),(2,'Z-2027-0002','плановая','средний','назначена','Плановое ТО по графику: TO-1 (визуальный осмотр, проверка креплений, замена масла и фильтров, проверка вибрации).',NULL,1,5,1,6,1,'2026-11-28 19:54:45','2027-03-10 00:00:00',NULL,NULL,NULL,NULL,NULL);
/*!40000 ALTER TABLE `work_orders` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_before_insert_work_order` BEFORE INSERT ON `work_orders` FOR EACH ROW begin
	if new.created_date > NOW() then
	 signal sqlstate '45000'
	 set MESSAGE_TEXT = 'Ошибка: дата создания не может быть позже текущей даты';
	end if;

	if new.planned_start_date is not null and new.planned_start_date <= new.created_date then
		signal sqlstate '45000'
		set MESSAGE_TEXT = 'Ошибка: плановая дата начала не должна быть раньше даты создания';
	end if;

	if new.fact_start_date is not null and new.fact_start_date < new.created_date then
		signal sqlstate '45000'
		set MESSAGE_TEXT = 'Ошибка: фактическая дата начала не должна быть раньше даты создания';
	end if;

	if new.fact_end_date is not null and new.fact_end_date <= new.fact_start_date then
		signal sqlstate '45000'
		set MESSAGE_TEXT = 'Ошибка: фактическая дата окончания должна быть позже фактической даты начала';
	end if;
end */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_before_update_work_order` BEFORE UPDATE ON `work_orders` FOR EACH ROW begin
	if new.created_date > NOW() then
	 signal sqlstate '45000'
	 set MESSAGE_TEXT = 'Ошибка: дата создания не может быть позже текущей даты';
	end if;

	if new.planned_start_date is not null and new.planned_start_date < new.created_date then
		signal sqlstate '45000'
		set MESSAGE_TEXT = 'Ошибка: плановая дата начала не должна быть раньше даты создания';
	end if;

	if new.fact_start_date is not null and new.fact_start_date < new.created_date then
		signal sqlstate '45000'
		set MESSAGE_TEXT = 'Ошибка: фактическая дата начала не должна быть раньше даты создания';
	end if;

	if new.fact_end_date is not null and new.fact_end_date <= new.fact_start_date then
		signal sqlstate '45000'
		set MESSAGE_TEXT = 'Ошибка: фактическая дата окончания должна быть позже фактической даты начала';
	end if;
end */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `workshops`
--

DROP TABLE IF EXISTS `workshops`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `workshops` (
  `id` int NOT NULL AUTO_INCREMENT,
  `title` varchar(100) NOT NULL,
  `description` text NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `workshops_unique` (`title`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `workshops`
--

LOCK TABLES `workshops` WRITE;
/*!40000 ALTER TABLE `workshops` DISABLE KEYS */;
INSERT INTO `workshops` VALUES (1,'Механосборочный цех (МСЦ)','Изготовление и сборка корпусных деталей, механическая обработка заготовок. Критическое оборудование: 16К20, 6Р13Ф3. Плановый простой: 1 раз в месяц на профилактическое ТО (2-й выходной день); пик нагрузки в IV квартале.'),(2,'Сварочно-термический цех (СТЦ)','Сварочные работы, термическая обработка деталей, нанесение защитных покрытий. Тяжёлые условия эксплуатации (высокая температура, загазованность), повышенная нагрузка на сварочные аппараты; ежемесячное и сезонное ТО перед зимним периодом.'),(3,'Электротехнический цех (ЭТЦ)','Ремонт и обслуживание электрооборудования, наладка систем управления, КИПиА. Высокий износ трансформаторного оборудования, регулярная проверка изоляции и сопротивления; сезонный пик аварийности в июле–августе.');
/*!40000 ALTER TABLE `workshops` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'chempionship_db'
--
/*!50003 DROP FUNCTION IF EXISTS `calculate_of_downtime_func` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` FUNCTION `calculate_of_downtime_func`(p_equipment_id int, p_date_start Date, p_date_end Date) RETURNS decimal(10,2)
    READS SQL DATA
begin
	declare v_hours DECIMAL(10,2) default 0;
	select coalesce (sum(timestampdiff(hour, fact_start_date, coalesce(fact_end_date, NOW()))), 0) into v_hours
	from work_orders
	where id_equipment = p_equipment_id
		and status in ('в работе', 'выполнена')
		and fact_start_date between p_date_start and p_date_end;

	return v_hours;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP FUNCTION IF EXISTS `calculate_planned_date_func` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` FUNCTION `calculate_planned_date_func`(p_equip_id int, p_maintance_id int) RETURNS date
    READS SQL DATA
begin
	declare v_days int;
	declare v_last_date date;

	select interval_value into v_days
	from maintenance_types
	where id = p_maintance_id and interval_type = 'дни';
	
	select max(date(fact_end_date)) into v_last_date
	from work_orders
	where id_equipment = p_equip_id
		and id_maintenance = p_maintance_id
		and status in ('выполнена', 'закрыта');
	
	if v_last_date is null then
		select commission_date into v_last_date
		from equipments
		where id = p_equip_id;
	end if;
	
	return date_add(v_last_date, interval v_days DAY);
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `create_workship_report` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `create_workship_report`(
	in p_shop_id int,
	in p_start_date Datetime,
	in p_end_date datetime)
begin
	-- 1. Количество оборудования в цехе по статусам
    SELECT
        COUNT(*) AS total_equipment,
        SUM(status = 'в работе') AS in_work,
        SUM(status = 'в ремонте') AS in_repair,
        SUM(status = 'в простое') AS in_idle,
        SUM(status = 'выведено из эксплуатации') AS decommissioned
    FROM `equipments`
    WHERE id_work = p_shop_id AND is_delete = 0;

    -- 2. Статистика по заявкам, простоям и среднему времени выполнения
    SELECT
        COUNT(*) AS created_orders,
        SUM(wo.status IN ('выполнена', 'закрыта')) AS completed_orders,
        SUM(wo.status NOT IN ('выполнена', 'закрыта', 'отменена') AND wo.planned_end_date < NOW()) AS overdue_orders,
        COALESCE(SUM(TIMESTAMPDIFF(HOUR, wo.fact_start_date, wo.fact_end_date)), 0) AS total_downtime_hours,
        ROUND(AVG(TIMESTAMPDIFF(HOUR, wo.fact_start_date, wo.fact_end_date)), 2) AS avg_completion_hours
    FROM `work_orders` wo
    JOIN `equipments` e ON e.id = wo.id_equipment
    WHERE e.id_work = p_shop_id
      AND wo.created_date BETWEEN p_start_date AND p_end_date;

    -- 3. Самые частые причины отказов
    SELECT
        wo.reason AS failure_reason,
        COUNT(*) AS count_orders
    FROM `work_orders` wo
    JOIN `equipments` e ON e.id = wo.id_equipment
    WHERE e.id_work = p_shop_id
      AND wo.reason IS NOT NULL
      AND wo.created_date BETWEEN p_start_date AND p_end_date
    GROUP BY wo.reason
    ORDER BY count_orders DESC
    LIMIT 5;

    -- 4. Топ-5 материалов по расходу
    SELECT
        m.article,
        m.title AS material_name,
        m.unit,
        SUM(mw.quantity) AS total_used
    FROM `material_writeoffs` mw
    JOIN `materials` m ON m.id = mw.id_material
    JOIN `work_orders` wo ON wo.id = mw.id_order
    JOIN `equipments` e ON e.id = wo.id_equipment
    WHERE e.id_work = p_shop_id
      AND mw.writeoff_date BETWEEN p_start_date AND p_end_date
    GROUP BY m.id, m.article, m.title, m.unit
    ORDER BY total_used DESC
    LIMIT 5;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
SET @@SESSION.SQL_LOG_BIN = @MYSQLDUMP_TEMP_LOG_BIN;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-04 23:58:59

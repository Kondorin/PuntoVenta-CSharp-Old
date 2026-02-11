-- phpMyAdmin SQL Dump
-- version 5.1.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 17-09-2021 a las 10:51:04
-- Versión del servidor: 10.4.21-MariaDB
-- Versión de PHP: 8.0.10

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `tienda`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `productos`
--

CREATE TABLE `productos` (
  `id` int(11) NOT NULL,
  `codigo` varchar(50) COLLATE utf8_spanish_ci DEFAULT NULL,
  `producto` varchar(100) COLLATE utf8_spanish_ci DEFAULT NULL,
  `size` varchar(50) COLLATE utf8_spanish_ci DEFAULT NULL,
  `precio` decimal(10,2) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_spanish_ci;

--
-- Volcado de datos para la tabla `productos`
--

INSERT INTO `productos` (`id`, `codigo`, `producto`, `size`, `precio`) VALUES
(1, '12345', 'GALLETAS MARIAS GAMESA 35 GRAMOS', '', '16.00'),
(2, '123456', 'PEPSI 600 ML', '600 ML', '13.00'),
(3, '12313122132131231', 'Suavitel aroma flores purpura 1 litro', 'grande', '50.00'),
(4, '1231232', 'JABON EN POLVO ACE', '50 GRAMOS', '39.00'),
(5, '1231841', 'JABON LIQUIDO AXION', '100 ML', '28.00'),
(6, '1229991', 'QUESO PHILADELPHIA EN BARRA', '20 GRAMOS', '15.00'),
(7, '8318112', 'SOPA MARUSHAN HABANERO', '30 GRAMOS', '10.00'),
(8, '2291912', 'CHORIZO DE PAVO FUD', 'GRANDE', '31.00'),
(9, '3123123', 'escoba', 'grande', '51.00'),
(10, '43434343', 'cafe combate', '30 gramos', '14.50'),
(11, '2910129', 'Cacahuates japoneses 15 gramos', '15 gramos', '12.00'),
(13, '1234567', 'Toalla femenina con alas', 'grande', '41.00'),
(14, '1249195', 'Arroz Ley 1 kg', '1 kg', '35.00'),
(15, '1214412', 'SALSA SONORA CON LIMON 35 ML', '35 ml', '23.00'),
(16, '12312412', 'Roles de canela glaseados grandes 40 gramos', 'grandes', '20.00'),
(17, '2138181', 'Mantequilla la villita 50 gramos', '50 gramos', '57.53'),
(18, '2391981239', 'Galletas arcoiris', '15 gramos', '15.00'),
(19, '2817271', 'Galletas principe 20 gramos', '20 gramos', '20.00'),
(20, '21388212', 'Galletas polvorones grandes 50 gramos', 'grandes', '22.00'),
(21, '12382881', 'Galletas emperador 15 gramos', '15 gramos', '12.00'),
(22, '23828122', 'Sabritas doritos chicos 22 gramos', '22 gramos', '15.00'),
(23, '21727771', 'Sabritas tostitos chicos 22 gramos', '22 gramos', '15.50'),
(24, '2111727', 'Sabritas cheetos flaming hot 18 gramos', '18 gramos', '10.50'),
(25, '21873122', 'Sabritas rancheritos chicos 22 gramos', '22 gramos', '9.50'),
(26, '88371721', 'Sabritas crujitos chicos 22 gramos', '22 gramos', '12.00'),
(27, '12348212', 'Galletas suavicremas 20 gramos', '20 gramos', '13.00'),
(28, '22818272', 'Soda sprite 600 ml', '600 ml', '16.50'),
(29, '73312212', 'Yoghurt LALA 250 ML ', '250 ML', '18.50'),
(30, '12888212', 'Queso amarillo bolsita', 'bolsita', '1.50'),
(31, '991222123', 'Frijoles LA MESA charola ', 'charola', '22.00'),
(32, '2818182821', 'Leche YAQUI Litro', 'Litro', '24.50'),
(33, '12312412312', 'JAMON PAVO ', 'chico', '17.50'),
(34, '13274717', 'Sandia grande', 'grande', '50.00'),
(37, '1234567891234', 'PRODUCTO PRUEBA', 'PRUEBA', '150.00'),
(48, '7501361111501', 'TALCO PARA PATAS GRANDE', 'GRANDE', '101.00'),
(49, '673916031033', 'TIO NACHO MANZANILLA ', 'GRANDE', '250.00'),
(50, '7501165011786', 'PHARMATON CAPSULAS CASHI SHIN QUERER Ñ', 'grande', '220.00'),
(51, '1281982319', 'LASKDLSAKDLASKDLSAKDALSKDLAKDLASKDLSAKDLAKSDLAKDLASKDLASKDLASKD LAKSLD KSA LDAKSLDKASLDKLA KDALSKD L', 'sa', '50.00'),
(52, '412131213', 'SEARCH FOR LOREM IPSUMWILL UNCOVER MANY WEB SITES STILL IN THEIR INFANCY. VARIOUS VERSIONS HAVE EVOL', '321', '5.00'),
(53, '3213213321', 'KJSDAKJDKAJDASKJDASKD\r\nKASJDKASJDKASJDKASJDKASDJAKSDJAKSDJASKJAS\r\nAKSDJSAKDJSAKDAJSKDJASKD\r\n KJSDAKJ', '23123', '32.00'),
(54, '2938923982', 'HABIA UNA VEZ UNA HISTORIA QUE TE VOY A CONTAR SOBRE UNOS ENANITOS QUE AYUDABAN A LA CENICIENTA A DE', '923', '98.00'),
(55, '111', 'QUESO COUTAGE', 'grande', '20.50'),
(56, '123', 'CABALLO DE PALO', '', '122.00'),
(57, '122', 'CABALLITO DE PALITOTL', '', '40.00'),
(58, '7500435145480', 'PASTILLAS NIQUIL Z           ', '', '100.00'),
(59, '1234', 'PRODUCTO PRUEBA LENTO', '', '200.00'),
(60, '750', 'PROBANDO LENTITUD', '', '231.00'),
(61, '7501031310012', 'PEPSI EJEMPLO 600 ML', '', '12.00'),
(65, '123422', 'ASDAS', 'asd', '123.00'),
(66, '39239283', '\r\nCALABAZAS\r\n', '', '290.00'),
(67, '3123141', 'ELOTES COCIDOS PARA LOS TAMALES', '', '30.00'),
(68, '12312312', 'AJDKASJDKASD', '', '999.99'),
(69, '12312', 'ASDASDAS', 'ASDA', '231.00'),
(70, '31321', 'CARNE ADOBADA', '', '231.00'),
(71, '5511929', 'ALBAHACA SECA', '', '12.50'),
(72, '21312', 'CHOCOROLL MARINELA', '', '21.00'),
(73, '9229191', 'CHICHAROS DE LATA EL VALLE', '', '49.00'),
(74, '8828181', 'CARNE SECA DEL MONGE', '', '100.00'),
(75, '2932231', 'CARNE NO SECA DEL MONGE', '', '232.00'),
(76, '21112', 'LOREM IPSUM DOLOR SIT AMET, CONSECTETUR ADIPISCING ELIT. VESTIBULUM NEC NIBH INTERDUM, IACULIS FELIS', '', '50.00');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `ventas`
--

CREATE TABLE `ventas` (
  `noVenta` int(10) NOT NULL,
  `total` decimal(10,2) DEFAULT NULL,
  `day` varchar(6) COLLATE utf8_spanish_ci DEFAULT NULL,
  `month` varchar(6) COLLATE utf8_spanish_ci DEFAULT NULL,
  `year` varchar(6) COLLATE utf8_spanish_ci DEFAULT NULL,
  `time` varchar(10) COLLATE utf8_spanish_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_spanish_ci;

--
-- Volcado de datos para la tabla `ventas`
--

INSERT INTO `ventas` (`noVenta`, `total`, `day`, `month`, `year`, `time`) VALUES
(6, '39.00', '23', '2', '2021', '8:47 p. m.'),
(7, '196.00', '23', '2', '2021', '8:47 p. m.'),
(8, '50.00', '23', '2', '2021', '8:47 p. m.'),
(9, '81.00', '23', '3', '2021', '10:05 p. m'),
(10, '65.00', '23', '2', '2021', '10:08 p. m'),
(11, '125.50', '24', '2', '2021', '5:05 a. m.'),
(12, '75.50', '24', '2', '2021', '5:06 a. m.'),
(13, '80.00', '24', '2', '2021', '6:13 p. m.'),
(14, '130.00', '24', '2', '2021', '6:27 p. m.'),
(15, '34.55', '24', '2', '2021', '8:24 p. m.'),
(16, '57.53', '24', '2', '2021', '8:25 p. m.'),
(17, '135.10', '24', '2', '2021', '9:37 p. m.'),
(18, '14.00', '24', '2', '2021', '10:58 p. m'),
(19, '29.00', '28', '2', '2021', '12:55 a. m'),
(20, '88.00', '28', '2', '2021', '4:54 p. m.'),
(21, '50.00', '13', '9', '2021', '12:59 a. m'),
(22, '148.00', '13', '9', '2021', '1:24 a. m.'),
(23, '190.00', '13', '9', '2021', '1:28 a. m.'),
(24, '50.00', '13', '9', '2021', '1:32 a. m.'),
(25, '6.00', '13', '9', '2021', '2:22 a. m.'),
(26, '2.00', '13', '9', '2021', '2:24 a. m.'),
(27, '10.00', '13', '9', '2021', '2:25 a. m.'),
(28, '45.00', '13', '9', '2021', '2:31 a. m.'),
(29, '607.00', '13', '9', '2021', '11:47 p. m'),
(30, '340.50', '14', '9', '2021', '1:56 a. m.'),
(31, '300.00', '14', '9', '2021', '11:26 p. m'),
(32, '999.99', '14', '9', '2021', '11:40 p. m'),
(33, '369.00', '15', '9', '2021', '9:11 p. m.'),
(34, '454.50', '15', '9', '2021', '11:44 p. m'),
(35, '123.00', '16', '9', '2021', '3:25 p. m.'),
(36, '869.00', '16', '9', '2021', '7:11 p. m.'),
(37, '666.00', '17', '9', '2021', '1:37 a. m.'),
(38, '888.00', '17', '9', '2021', '1:38 a. m.'),
(39, '999.99', '17', '9', '2021', '1:39 a. m.'),
(40, '999.99', '17', '9', '2021', '1:39 a. m.'),
(41, '999.99', '17', '9', '2021', '1:40 a. m.'),
(42, '999.99', '17', '9', '2021', '1:42 a. m.');

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `productos`
--
ALTER TABLE `productos`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_codigo` (`codigo`);

--
-- Indices de la tabla `ventas`
--
ALTER TABLE `ventas`
  ADD PRIMARY KEY (`noVenta`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `productos`
--
ALTER TABLE `productos`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=77;

--
-- AUTO_INCREMENT de la tabla `ventas`
--
ALTER TABLE `ventas`
  MODIFY `noVenta` int(10) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=43;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

-- --------------------------------------------------------------------------------
-- Name: Sam Klassen
 
-- Abstract: FlyMe2theMoon
-- --------------------------------------------------------------------------------

-- --------------------------------------------------------------------------------
-- Options
-- --------------------------------------------------------------------------------
USE dbFlyMe2theMoon;     
SET NOCOUNT ON;  

-- --------------------------------------------------------------------------------
--						Problem #10
-- --------------------------------------------------------------------------------

-- Drop Table Statements
IF OBJECT_ID ('TPilotFlights')							IS NOT NULL DROP TABLE TPilotFlights
IF OBJECT_ID ('TAttendantFlights')						IS NOT NULL DROP TABLE TAttendantFlights
IF OBJECT_ID ('TFlightPassengers')						IS NOT NULL DROP TABLE TFlightPassengers
IF OBJECT_ID ('TMaintenanceMaintenanceWorkers')			IS NOT NULL DROP TABLE TMaintenanceMaintenanceWorkers

IF OBJECT_ID ('TPassengers')			IS NOT NULL DROP TABLE TPassengers
IF OBJECT_ID ('TPilots')				IS NOT NULL DROP TABLE TPilots
IF OBJECT_ID ('TAttendants')			IS NOT NULL DROP TABLE TAttendants
IF OBJECT_ID ('TMaintenanceWorkers')	IS NOT NULL DROP TABLE TMaintenanceWorkers
IF OBJECT_ID ( 'TEmployees' )			IS NOT NULL DROP TABLE TEmployees
IF OBJECT_ID ( 'TEmployeeRoles')		IS NOT NULL DROP TABLE TEmployeeRoles

IF OBJECT_ID ('TFlights')				IS NOT NULL DROP TABLE TFlights
IF OBJECT_ID ('TMaintenances')			IS NOT NULL DROP TABLE TMaintenances
IF OBJECT_ID ('TPlanes')				IS NOT NULL DROP TABLE TPlanes
IF OBJECT_ID ('TPlaneTypes')			IS NOT NULL DROP TABLE TPlaneTypes
IF OBJECT_ID ('TPilotRoles')			IS NOT NULL DROP TABLE TPilotRoles
IF OBJECT_ID ('TAirports')				IS NOT NULL DROP TABLE TAirports
IF OBJECT_ID ('TStates')				IS NOT NULL DROP TABLE TStates

IF OBJECT_ID ( 'uspPilotPastFlightMiles' )			IS NOT NULL DROP PROCEDURE uspPilotPastFlightMiles
IF OBJECT_ID ( 'uspCustomerPastFlightMiles' )		IS NOT NULL DROP PROCEDURE uspCustomerPastFlightMiles
IF OBJECT_ID ( 'uspAttendantPastFlightsMiles' )		IS NOT NULL DROP PROCEDURE uspAttendantPastFlightsMiles
IF OBJECT_ID ( 'uspCustomerFutureFlightsMiles' )	IS NOT NULL DROP PROCEDURE uspCustomerFutureFlightsMiles
IF OBJECT_ID ( 'uspPassengerCount' )				IS NOT NULL DROP PROCEDURE uspPassengerCount
IF OBJECT_ID ( 'uspPassengerFlightCount' )			IS NOT NULL DROP PROCEDURE uspPassengerFlightCount
IF OBJECT_ID ( 'uspAddPassenger' )				    IS NOT NULL DROP PROCEDURE uspAddPassenger
IF OBJECT_ID ( 'uspUpdatePassenger' )				IS NOT NULL DROP PROCEDURE uspUpdatePassenger
IF OBJECT_ID ( 'uspDeletePilot' )					IS NOT NULL DROP PROCEDURE uspDeletePilot
IF OBJECT_ID ( 'uspAddPilot' )						IS NOT NULL DROP PROCEDURE uspAddPilot
IF OBJECT_ID ( 'uspUpdatePilot' )						IS NOT NULL DROP PROCEDURE uspUpdatePilot
IF OBJECT_ID ( 'uspAddAttendant' )						IS NOT NULL DROP PROCEDURE uspAddAttendant
IF OBJECT_ID ( 'uspUpdateAttendant' )						IS NOT NULL DROP PROCEDURE uspUpdateAttendant
IF OBJECT_ID ( 'uspAddFutureFlight' )						IS NOT NULL DROP PROCEDURE uspAddFutureFlight
IF OBJECT_ID ( 'uspFlightPassengerCount' )				IS NOT NULL DROP PROCEDURE uspFlightPassengerCount
IF OBJECT_ID ( 'uspFlightInfo' )				IS NOT NULL DROP PROCEDURE uspFlightInfo
IF OBJECT_ID ( 'uspPassengerPastFlightCount' )				IS NOT NULL DROP PROCEDURE uspPassengerPastFlightCount
IF OBJECT_ID ( 'uspPassengerBDay' )				    IS NOT NULL DROP PROCEDURE uspPassengerBDay





-- --------------------------------------------------------------------------------
--	Step #1 : Create table 
-- --------------------------------------------------------------------------------

CREATE TABLE TPassengers
(
	 intPassengerID				INTEGER			NOT NULL
	,strFirstName				VARCHAR(255)	NOT NULL
	,strLastName				VARCHAR(255)	NOT NULL
	,strAddress					VARCHAR(255)	NOT NULL
	,strCity					VARCHAR(255)	NOT NULL
	,intStateID					INTEGER			NOT NULL
	,strZip						VARCHAR(255)	NOT NULL
	,strPhoneNumber				VARCHAR(255)	NOT NULL
	,strEmail					VARCHAR(255)	NOT NULL
	,strPassengerLoginID		VARCHAR(255)	NOT NULL
	,strPassengerPassword		VARCHAR(255)	NOT NULL
	,dtmPassengerDateOfBirth	DATETIME		NOT NULL

	,CONSTRAINT TPassengers_PK PRIMARY KEY ( intPassengerID )
)


CREATE TABLE TPilots
(
	 intPilotID				INTEGER			NOT NULL
	,strFirstName			VARCHAR(255)	NOT NULL
	,strLastName			VARCHAR(255)	NOT NULL
	,strEmployeeID			VARCHAR(255)	NOT NULL
	,dtmDateOfHire			DATETIME		NOT NULL
	,dtmDateOfTermination	DATETIME		NOT NULL
	,dtmDateOfLicense		DATETIME		NOT NULL
	,intPilotRoleID			INTEGER			NOT NULL
	,intEmployeeID			INTEGER			NOT NULL
	,CONSTRAINT TPilots_PK PRIMARY KEY ( intPilotID )
)


CREATE TABLE TAttendants
(
	 intAttendantID			INTEGER			NOT NULL
	,strFirstName			VARCHAR(255)	NOT NULL
	,strLastName			VARCHAR(255)	NOT NULL
	,strEmployeeID			VARCHAR(255)	NOT NULL
	,dtmDateOfHire			DATETIME		NOT NULL
	,dtmDateOfTermination	DATETIME		NOT NULL
	,intEmployeeID			INTEGER			NOT NULL
	,CONSTRAINT TAttendants_PK PRIMARY KEY ( intAttendantID )
)


CREATE TABLE TMaintenanceWorkers
(
	 intMaintenanceWorkerID	INTEGER			NOT NULL
	,strFirstName			VARCHAR(255)	NOT NULL
	,strLastName			VARCHAR(255)	NOT NULL
	,strEmployeeID			VARCHAR(255)	NOT NULL
	,dtmDateOfHire			DATETIME		NOT NULL
	,dtmDateOfTermination	DATETIME		NOT NULL
	,dtmDateOfCertification	DATETIME		NOT NULL
	,CONSTRAINT TMaintenanceWorkers_PK PRIMARY KEY ( intMaintenanceWorkerID )
)


CREATE TABLE TStates
(
	 intStateID			INTEGER			NOT NULL
	,strState			VARCHAR(255)	NOT NULL
	,CONSTRAINT TStates_PK PRIMARY KEY ( intStateID )
)


CREATE TABLE TFlights
(
	 intFlightID			INTEGER			NOT NULL
	,strFlightNumber		VARCHAR(255)	NOT NULL
	,dtmFlightDate			DATETIME		NOT NULL
	,dtmTimeofDeparture		TIME			NOT NULL
	,dtmTimeOfLanding		TIME			NOT NULL
	,intFromAirportID		INTEGER			NOT NULL
	,intToAirportID			INTEGER			NOT NULL
	,intMilesFlown			INTEGER			NOT NULL
	,intPlaneID				INTEGER			NOT NULL
	,CONSTRAINT TFlights_PK PRIMARY KEY ( intFlightID )
)


CREATE TABLE TMaintenances
(
	 intMaintenanceID		INTEGER			NOT NULL
	,strWorkCompleted		VARCHAR(8000)	NOT NULL
	,dtmMaintenanceDate		DATETIME		NOT NULL
	,intPlaneID				INTEGER			NOT NULL
	,CONSTRAINT TMaintenances_PK PRIMARY KEY ( intMaintenanceID )
)


CREATE TABLE TPlanes
(
	 intPlaneID				INTEGER			NOT NULL
	,strPlaneNumber			VARCHAR(255)	NOT NULL
	,intPlaneTypeID			INTEGER			NOT NULL
	,CONSTRAINT TPlanes_PK PRIMARY KEY ( intPlaneID )
)


CREATE TABLE TPlaneTypes	
(
	 intPlaneTypeID			INTEGER			NOT NULL
	,strPlaneType			VARCHAR(255)	NOT NULL
	,CONSTRAINT TPlaneTypes_PK PRIMARY KEY ( intPlaneTypeID )
)


CREATE TABLE TPilotRoles	
(
	 intPilotRoleID			INTEGER			NOT NULL
	,strPilotRole			VARCHAR(255)	NOT NULL
	,CONSTRAINT TPilotRoles_PK PRIMARY KEY ( intPilotRoleID )
)


CREATE TABLE TAirports
(
	 intAirportID			INTEGER			NOT NULL
	,strAirportCity			VARCHAR(255)	NOT NULL
	,strAirportCode			VARCHAR(255)	NOT NULL
	,CONSTRAINT TAirports_PK PRIMARY KEY ( intAirportID )
)


CREATE TABLE TPilotFlights
(
	 intPilotFlightID		INTEGER			NOT NULL
	,intPilotID				INTEGER			NOT NULL
	,intFlightID			INTEGER			NOT NULL
	,CONSTRAINT TPilotFlights_PK PRIMARY KEY ( intPilotFlightID )
)


CREATE TABLE TAttendantFlights
(
	 intAttendantFlightID		INTEGER			NOT NULL
	,intAttendantID				INTEGER			NOT NULL
	,intFlightID				INTEGER			NOT NULL
	,CONSTRAINT TAttendantFlights_PK PRIMARY KEY ( intAttendantFlightID )
)


CREATE TABLE TFlightPassengers
(
	 intFlightPassengerID		INTEGER			NOT NULL
	,intFlightID				INTEGER			NOT NULL
	,intPassengerID				INTEGER			NOT NULL
	,strSeat					VARCHAR(255)	NOT NULL
	,decFlightCost				DECIMAL(10,2)	
	,CONSTRAINT TFlightPassengers_PK PRIMARY KEY ( intFlightPassengerID )
)


CREATE TABLE TMaintenanceMaintenanceWorkers
(
	 intMaintenanceMaintenanceWorkerID		INTEGER			NOT NULL
	,intMaintenanceID						INTEGER			NOT NULL
	,intMaintenanceWorkerID					INTEGER			NOT NULL
	,intHours								INTEGER			NOT NULL
	,CONSTRAINT TMaintenanceMaintenanceWorkers_PK PRIMARY KEY ( intMaintenanceMaintenanceWorkerID )
)

CREATE TABLE TEmployees
(
	intEmployeeID							INTEGER			NOT NULL
   ,strEmployeeLoginID						VARCHAR(255)	NOT NULL
   ,strEmployeePassword						VARCHAR(255)	NOT NULL
   ,intEmployeeRoleID						INTEGER		NOT NULL
   ,CONSTRAINT TEmployees_PK PRIMARY KEY ( intEmployeeID )

)

CREATE TABLE TEmployeeRoles
(
	intEmployeeRoleID	INTEGER		NOT NULL
   ,strEmployeeRole		VARCHAR(255)	NOT NULL
   ,CONSTRAINT TEmployeeRoles_PK PRIMARY KEY ( intEmployeeRoleID )
)
-- --------------------------------------------------------------------------------
--	Step #2 : Establish Referential Integrity 
-- --------------------------------------------------------------------------------
--
-- #	Child							Parent						Column
-- -	-----							------						---------
-- 1	TPassengers						TStates						intStateID	
-- 2	TFlightPassenger				TPassengers					intPassengerID
-- 3	TFlights						TPlanes						intPlaneID
-- 4	TFlights						TAirports					intFromAiportID
-- 5	TFlights						TAirports					intToAiportID
-- 6	TPilotFlights					TFlights					intFlightID
-- 7	TAttendantFlights				TFlights					intFlightID
-- 8	TPilotFlights					TPilots						intPilotID
-- 9	TAttendantFlights				TAttendants					intAttendantID
-- 10	TPilots							TPilotRoles					intPilotRoleID
-- 11	TPlanes							TPlaneTypes					intPlaneTypeID
-- 12	TMaintenances					TPlanes						intPlaneID
-- 13	TMaintenanceMaintenanceWorkers	TMaintenance				intMaintenanceID
-- 14	TMaintenanceMaintenanceWorkers	TMaintenanceWorker			intMaintenanceWorkerID
-- 15	TFlightPassenger				TFlights					intFlightID
-- 16	TPilots							TEmployees					intEmployeeID
-- 17	TAttendants						TEmployees					intEmployeeID

--1
ALTER TABLE TPassengers ADD CONSTRAINT TPassengers_TStates_FK 
FOREIGN KEY ( intStateID ) REFERENCES TStates ( intStateID )

--2
ALTER TABLE TFlightPassengers ADD CONSTRAINT TPFlightPassengers_TPassengers_FK 
FOREIGN KEY ( intPassengerID ) REFERENCES TPassengers ( intPassengerID )

--3
ALTER TABLE TFlights	 ADD CONSTRAINT TFlights_TPlanes_FK 
FOREIGN KEY ( intPlaneID ) REFERENCES TPlanes ( intPlaneID )

--4
ALTER TABLE TFlights	 ADD CONSTRAINT TFlights_TFromAirports_FK 
FOREIGN KEY ( intFromAirportID ) REFERENCES TAirports ( intAirportID )

--5
ALTER TABLE TFlights	 ADD CONSTRAINT TFlights_TToAirports_FK 
FOREIGN KEY ( intToAirportID ) REFERENCES TAirports ( intAirportID )

--6
ALTER TABLE TPilotFlights	 ADD CONSTRAINT TPilotFlights_TFlights_FK 
FOREIGN KEY ( intFlightID ) REFERENCES TFlights (intFlightID )  

--7
ALTER TABLE TAttendantFlights	 ADD CONSTRAINT TAttendantFlights_TFlights_FK 
FOREIGN KEY ( intFlightID ) REFERENCES TFlights (intFlightID ) 

--8
ALTER TABLE TPilotFlights	 ADD CONSTRAINT TPilotFlights_TPilots_FK 
FOREIGN KEY ( intPilotID ) REFERENCES TPilots (intPilotID ) 

--9
ALTER TABLE TAttendantFlights	 ADD CONSTRAINT TAttendantFlights_TAttendants_FK 
FOREIGN KEY ( intAttendantID ) REFERENCES TAttendants (intAttendantID )

--10
ALTER TABLE TPilots	 ADD CONSTRAINT TPilots_TPilotRoles_FK 
FOREIGN KEY ( intPilotRoleID ) REFERENCES TPilotRoles (intPilotRoleID )  

--11
ALTER TABLE TPlanes	 ADD CONSTRAINT TPlanes_TPlaneTypes_FK 
FOREIGN KEY ( intPlaneTypeID ) REFERENCES TPlaneTypes (intPlaneTypeID )  

--12
ALTER TABLE TMaintenances	 ADD CONSTRAINT TMaintenances_TPlanes_FK 
FOREIGN KEY ( intPlaneID ) REFERENCES TPlanes (intPlaneID )  

--13
ALTER TABLE TMaintenanceMaintenanceWorkers	 ADD CONSTRAINT TMaintenanceMaintenanceWorkers_TMaintenances_FK 
FOREIGN KEY ( intMaintenanceID ) REFERENCES TMaintenances (intMaintenanceID ) 

--14
ALTER TABLE TMaintenanceMaintenanceWorkers	 ADD CONSTRAINT TMaintenanceMaintenanceWorkers_TMaintenanceWorkers_FK 
FOREIGN KEY ( intMaintenanceWorkerID ) REFERENCES TMaintenanceWorkers (intMaintenanceWorkerID ) 

--15
ALTER TABLE TFlightPassengers	 ADD CONSTRAINT TFlightPassengers_TFlights_FK 
FOREIGN KEY ( intFlightID ) REFERENCES TFlights (intFlightID ) 

-- 16
ALTER TABLE TPilots		ADD CONSTRAINT TPilots_TEmployees_FK
FOREIGN KEY ( intEmployeeID ) REFERENCES TEmployees ( intEmployeeID )

-- 17
ALTER TABLE TAttendants ADD CONSTRAINT TAttendants_TEmployees_FK
FOREIGN KEY ( intEmployeeID ) REFERENCES TEmployees ( intEmployeeID )

-- 18
ALTER TABLE TEmployees ADD CONSTRAINT TEmployees_TEmployeeRoles_FK
FOREIGN KEY (intEmployeeRoleID ) REFERENCES TEmployeeRoles (intEmployeeRoleID)

-- --------------------------------------------------------------------------------
--	Step #3 : Add Data - INSERTS
-- --------------------------------------------------------------------------------
INSERT INTO TStates( intStateID, strState)
VALUES				(1, 'Ohio')
				   ,(2, 'Kentucky')
				   ,(3, 'Indiana')


INSERT INTO TPilotRoles( intPilotRoleID, strPilotRole)
VALUES				(1, 'Co-Pilot')
				   ,(2, 'Captain')

				
INSERT INTO TPlaneTypes( intPlaneTypeID, strPlaneType)
VALUES				(1, 'Airbus A350')
				   ,(2, 'Boeing 747-8')
				   ,(3, 'Boeing 767-300F')


INSERT INTO TPlanes( intPlaneID, strPlaneNumber, intPlaneTypeID)
VALUES				(1, '4X887G', 1)
				   ,(2, '5HT78F', 2)
				   ,(3, '5TYY65', 2)
				   ,(4, '4UR522', 1)
				   ,(5, '6OP3PK', 3)
				   ,(6, '67TYHH', 3)


INSERT INTO TAirports( intAirportID, strAirportCity, strAirportCode)
VALUES				(1, 'Cincinnati', 'CVG')
				   ,(2, 'Miami', 'MIA')
				   ,(3, 'Ft. Meyer', 'RSW')
				   ,(4, 'Louisville',  'SDF')
				   ,(5, 'Denver', 'DEN')
				   ,(6, 'Orlando', 'MCO' )


INSERT INTO TPassengers (intPassengerID, strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail, strPassengerLoginID,strPassengerPassword, dtmPassengerDateOfBirth)
VALUES				  (1, 'Knelly', 'Nervious', '321 Elm St.', 'Cincinnati', 1, '45201', '5135553333', 'nnelly@gmail.com', 'KnellyNervious', 'Password1', '10/23/1965' )
					 ,(2, 'Orville', 'Waite', '987 Oak St.', 'Cleveland', 1, '45218', '5135556333', 'owright@gmail.com', 'OrvilleWaite', 'Password1234', '04/15/1980')
					 ,(3, 'Eileen', 'Awnewe', '1569 Windisch Rd.', 'Dayton', 1, '45069', '5135555333', 'eonewe1@yahoo.com', 'EileenAwnewe', 'Pword1','06/28/1995')
					 ,(4, 'Bob', 'Eninocean', '44561 Oak Ave.', 'Florence', 2, '45246', '8596663333', 'bobenocean@gmail.com', 'BobEninocean', 'Password2', '05/14/1985')
					 ,(5, 'Ware', 'Hyjeked', '44881 Pine Ave.', 'Aurora', 3, '45546', '2825553333', 'Hyjekedohmy@gmail.com', 'WareHyjeked', 'P455W0RDD33Z', '12/04/2000')
					 ,(6, 'Kay', 'Oss', '4484 Bushfield Ave.', 'Lawrenceburg', 3, '45546', '2825553333', 'wehavekayoss@gmail.com', 'KayOss', 'Password321', '05/24/2022')

INSERT INTO TEmployeeRoles (intEmployeeRoleID, strEmployeeRole)
VALUES					(1, 'Admin')
					   ,(2, 'Attendant')
					   ,(3, 'Pilot')

INSERT INTO TEmployees ( intEmployeeID, strEmployeeLoginID, strEmployeePassword, intEmployeeRoleID )
VALUES					(1, 'SamKlassen', 'Password', 1)
					   ,(2, 'DavidHatter', 'Admin', 1 )
					   ,(3, 'MillerTyme', 'Password3', 2)
					   ,(4, 'SherlyUjest', 'Password4', 2)
					   ,(5, 'BuhhBiy', 'Password5', 2)
					   ,(6, 'MylesAmanie', 'Password6', 2)
					   ,(7, 'WalkerToexet', 'Password7', 2)
					   ,(8, 'TipSeenow', 'Password8', 3)
					   ,(9, 'ImaSoring',  'Password9', 3)
					   ,(10, 'HughEncharge',  'Password10', 3)
					   ,(11, 'IwannaKnapp',  'Password11', 3)
					   ,(12, 'RoseEnnair',  'Password12', 3)
					 
INSERT INTO TPilots (intPilotID, strFirstName, strLastName, strEmployeeID, dtmDateofHire, dtmDateofTermination, dtmDateofLicense, intPilotRoleID, intEmployeeID)
VALUES				  (1, 'Tip', 'Seenow', '12121', '1/1/2015', '1/1/2099', '12/1/2014', 1, 8)
					 ,(2, 'Ima', 'Soring', '13322', '1/1/2016', '1/1/2099', '12/1/2015', 1, 9)
					 ,(3, 'Hugh', 'Encharge', '16666', '1/1/2017', '1/1/2099', '12/1/2016', 2, 10)
					 ,(4, 'Iwanna', 'Knapp', '17676', '1/1/2014', '1/1/2015', '12/1/2013', 1, 11)
					 ,(5, 'Rose', 'Ennair', '19909', '1/1/2012', '1/1/2099', '12/1/2011', 2, 12)


INSERT INTO TAttendants (intAttendantID, strFirstName, strLastName, strEmployeeID, dtmDateofHire, dtmDateofTermination, intEmployeeID)
VALUES				  (1, 'Miller', 'Tyme', '22121', '1/1/2015', '1/1/2099', 3)
					 ,(2, 'Sherley', 'Ujest', '23322', '1/1/2016', '1/1/2099', 4)
					 ,(3, 'Buhh', 'Biy', '26666', '1/1/2017', '1/1/2099', 5)
					 ,(4, 'Myles', 'Amanie', '27676', '1/1/2014', '1/1/2015', 6)
					 ,(5, 'Walker', 'Toexet', '29909', '1/1/2012', '1/1/2099', 7)


INSERT INTO TMaintenanceWorkers (intMaintenanceWorkerID, strFirstName, strLastName, strEmployeeID, dtmDateofHire, dtmDateofTermination, dtmDateOfCertification)
VALUES				  (1, 'Gressy', 'Nuckles', '32121', '1/1/2015', '1/1/2099', '12/1/2014')
					 ,(2, 'Bolt', 'Izamiss', '33322', '1/1/2016', '1/1/2099', '12/1/2015')
					 ,(3, 'Sharon', 'Urphood', '36666', '1/1/2017', '1/1/2099','12/1/2016')
					 ,(4, 'Ides', 'Racrozed', '37676', '1/1/2014', '1/1/2015','12/1/2013')
					

INSERT INTO TMaintenances (intMaintenanceID, strWorkCompleted, dtmMaintenanceDate, intPlaneID)
VALUES				  (1, 'Fixed Wing', '1/1/2022', 1)
					 ,(2, 'Repaired Flat Tire', '3/1/2022', 2)
					 ,(3, 'Added Wiper Fluid', '4/1/2022', 3)
					 ,(4, 'Tightened Engine to Wing', '5/1/2022', 2)
					 ,(5, '100,000 mile checkup', '3/10/2022', 4)
					 ,(6, 'Replaced Loose Door', '4/10/2022', 6)
					 ,(7, 'Trapped Raccoon in Cargo Hold', '5/1/2022', 6)


INSERT INTO TFlights (intFlightID, dtmFlightDate, strFlightNumber,  dtmTimeofDeparture, dtmTimeOfLanding, intFromAirportID, intToAirportID, intMilesFlown, intPlaneID)
VALUES				  (1, '4/1/2022', '111', '10:00:00', '12:00:00', 1, 2, 1200, 2)
					 ,(2, '4/4/2022', '222','13:00:00', '15:00:00', 1, 3, 1000, 2)
					 ,(3, '4/5/2022', '333','15:00:00', '17:00:00', 1, 5, 1200, 3)
					 ,(4, '4/16/2022','444', '10:00:00', '12:00:00', 4, 6, 1100, 3)
					 ,(5, '3/14/2022','555', '18:00:00', '20:00:00', 2, 1, 1200, 3)
					 ,(6, '3/21/2022','666', '19:00:00', '21:00:00', 3, 1, 1000, 1)
					 ,(7, '3/11/2022', '777','20:00:00', '22:00:00', 3, 6, 1400, 4)
					 ,(8, '3/17/2022', '888','09:00:00', '11:00:00', 6, 4, 1100, 5)
					 ,(9, '4/19/2022', '999','08:00:00', '10:00:00', 4, 2, 1000, 6)
					 ,(10, '4/22/2022', '091','10:00:00', '12:00:00', 2, 1, 1200, 6)
					 ,(11, '5/23/2025', '101', '12:00:00', '16:00:00', 2, 3, 700, 5)
					 ,(12, '6/20/2025', '102', '09:00:00', '13:00:00', 3, 2, 1500, 1)
					 ,(13, '6/21/2025', '103', '07:45:00', '08:00:00', 6, 1, 800, 4)
					 ,(14, '7/10/2025', '104', '13:00:00', '20:00:00', 2, 5, 1200, 4)
					 ,(15, '12/25/2024', '095', '01:00:00', '09:00:00', 5, 3, 500, 1)

INSERT INTO TPilotFlights ( intPilotFlightID, intPilotID, intFlightID)
VALUES				 ( 1, 1, 2 )
					,( 2, 1, 3 )
					,( 3, 3, 3 )
					,( 4, 3, 2 )
					,( 5, 5, 1 )
					,( 6, 2, 1 )
					,( 7, 3, 4 )
					,( 8, 2, 4 )
					,( 9, 2, 5 )
					,( 10, 3, 5 )
					,( 11, 5, 6 )
					,( 12, 1, 6 )


INSERT INTO TAttendantFlights ( intAttendantFlightID, intAttendantID, intFlightID)
VALUES				( 1, 1, 2 )
					,( 2, 2, 3 )
					,( 3, 3, 3 )
					,( 4, 4, 2 )
					,( 5, 5, 1 )
					,( 6, 1, 1 )
					,( 7, 2, 4 )
					,( 8, 3, 4 )
					,( 9, 4, 5 )
					,( 10, 5, 5 )
					,( 11, 5, 6 )
					,( 12, 1, 6 )
					

INSERT INTO TFlightPassengers ( intFlightPassengerID, intFlightID, intPassengerID, strSeat)
VALUES				 ( 1, 1, 1, '1A')
					,( 2, 1, 2, '2A' )
					,( 3, 1, 3, '1B' )
					,( 4, 1, 4, '1C' )
					,( 5, 1, 5, '1D' )
					,( 6, 2, 5, '1A' )
					,( 7, 2, 4, '2A' )
					,( 8, 2, 3, '1B' )
					,( 9, 3, 1, '1B' )
					,( 10, 3, 2, '2A' )
					,( 11, 3, 3, '1B' )
					,( 12, 3, 4, '1C' )
					,( 13, 3, 5, '1D' )
					,( 14, 4, 2, '1A' )
					,( 15, 4, 3, '1B' )
					,( 16, 4, 4, '1C' )
					,( 17, 4, 5, '1D' )
					,( 18, 5, 1, '1A' )
					,( 19, 5, 2, '2A' )
					,( 20, 5, 3, '1B' )
					,( 21, 5, 4, '2B' )
					,( 22, 6, 1, '1A' )
					,( 23, 6, 2, '2A' )
					,( 24, 6, 3, '3A' )
					

INSERT INTO TMaintenanceMaintenanceWorkers ( intMaintenanceMaintenanceWorkerID, intMaintenanceID, intMaintenanceWorkerID, intHours)
VALUES				 ( 1, 2, 1, 2 )
					,( 2, 4, 1, 3 )
					,( 3, 2, 3, 4 )
					,( 4, 1, 4, 2 )
					,( 5, 3, 4, 2 )
					,( 6, 4, 3, 5 )
					,( 7, 5, 1, 7 )
					,( 8, 6, 1, 2 )
					,( 9, 7, 3, 4 )
					,( 10, 4, 4, 1 )
					,( 11, 3, 3, 4 )
					,( 12, 7, 3, 8 )



-- --------------------------------------------------------------------------------
--	Stored Procs for Project 2 - enhancement 1
-- --------------------------------------------------------------------------------
GO
CREATE PROCEDURE uspPilotPastFlightMiles
	(@intPilotID AS INTEGER)
AS
BEGIN
SELECT
	SUM(TFlights.intMilesFlown) as TotalMiles
	,TPilots.intPilotID
FROM
	TFlights JOIN TPilotFlights
	on TFlights.intFlightID = TPilotFlights.intFlightID

	JOIN TPilots
	on TPilots.intPilotID = TPilotFlights.intPilotID
WHERE
TPilots.intPilotID = @intPilotID and CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)
GROUP BY
TPilots.intPilotID
END
GO

GO
CREATE PROCEDURE uspCustomerPastFlightMiles
	(@intCustomerID as INTEGER)
AS
BEGIN
SELECT
	SUM(TFlights.intMilesFlown) as TotalMiles
	,TPassengers.intPassengerID
FROM
	TFlights JOIN TFlightPassengers
	on TFlights.intFlightID = TFlightPassengers.intFlightID

	JOIN TPassengers
	on TPassengers.intPassengerID = TFlightPassengers.intPassengerID
WHERE
TPassengers.intPassengerID = @intCustomerID and CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)
GROUP BY
TPassengers.intPassengerID
END
GO

GO
CREATE PROCEDURE uspAttendantPastFlightsMiles
	(@intAttendantID as integer)
AS
BEGIN
SELECT
	SUM(TFlights.intMilesFlown) as TotalMiles
	,TAttendants.intAttendantID
FROM
	TFlights JOIN TAttendantFlights
	on TFlights.intFlightID = TAttendantFlights.intFlightID

	JOIN TAttendants
	on TAttendants.intAttendantID = TAttendantFlights.intAttendantID
WHERE
TAttendants.intAttendantID = @intAttendantID and CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)
GROUP BY
TAttendants.intAttendantID
END
GO

GO
CREATE PROCEDURE uspCustomerFutureFlightsMiles
 (@intCustomerID as integer)
AS
BEGIN
SELECT
	SUM(TFlights.intMilesFlown) as TotalMiles
	,TPassengers.intPassengerID
FROM
	TFlights JOIN TFlightPassengers
	on TFlights.intFlightID = TFlightPassengers.intFlightID

	JOIN TPassengers
	on TPassengers.intPassengerID = TFlightPassengers.intPassengerID
WHERE
TPassengers.intPassengerID = @intCustomerID and CAST(TFlights.dtmFlightDate AS DATETIME) > cast(GETDATE() as DATETIME)
GROUP BY
TPassengers.intPassengerID
END
GO

GO
CREATE PROCEDURE uspPassengerCount
AS
BEGIN
SELECT
 COUNT(TPassengers.intPassengerID) as PassengerCount
FROM
	TPassengers
END
GO

GO
CREATE PROCEDURE uspPassengerFlightCount
AS
BEGIN
SELECT
COUNT(TFlightPassengers.intFlightPassengerID) as PassengerFlightCount
FROM
TFlights JOIN TFlightPassengers
on TFlights.intFlightID = TFlightPassengers.intFlightID

JOIN TPassengers
on TPassengers.intPassengerID = TFlightPassengers.intPassengerID
WHERE
CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)
END
GO

-- --------------------------------------------------------------------------------
--	Stored Procs for Project 2 - enhancement 2
-- --------------------------------------------------------------------------------
GO
CREATE PROCEDURE uspAddPassenger
     @intPassengerID				AS INTEGER OUTPUT
    ,@strFirstName				AS VARCHAR(255)
    ,@strLastName				AS VARCHAR(255)
    ,@strAddress				AS VARCHAR(255)
    ,@strCity					AS VARCHAR(255) 
    ,@intState					AS INTEGER 
    ,@strZip					AS VARCHAR(255)
	,@strPhoneNumber			AS VARCHAR(255)
	,@strEmail					AS VARCHAR(255)
	,@strPassengerLoginID		AS VARCHAR(255)
	,@strPassengerPassword	    AS VARCHAR(255)
	,@dtmPassengerDateOfBirth	AS DATETIME
    
       
AS
SET XACT_ABORT ON --terminate and rollback if any errors
BEGIN TRANSACTION
    SELECT @intPassengerID = MAX(intPassengerID) + 1 
    FROM TPassengers (TABLOCKX) -- lock table until end of transaction
    -- default to 1 if table is empty
    SELECT @intPassengerID = COALESCE(@intPassengerID, 1)

    INSERT INTO TPassengers(intPassengerID, strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail, strPassengerLoginID, strPassengerPassword, dtmPassengerDateOfBirth)
    VALUES (@intPassengerID, @strFirstName, @strLastName, @strAddress, @strCity, @intState, @strZip, @strPhoneNumber, @strEmail, @strPassengerLoginID, @strPassengerPassword, @dtmPassengerDateOfBirth)

COMMIT TRANSACTION
GO

GO
CREATE PROCEDURE uspUpdatePassenger
	 @intPassengerID				AS INTEGER OUTPUT
    ,@strFirstName				AS VARCHAR(255)
    ,@strLastName				AS VARCHAR(255)
    ,@strAddress				AS VARCHAR(255)
    ,@strCity					AS VARCHAR(255) 
    ,@intState					AS INTEGER 
    ,@strZip					AS VARCHAR(255)
	,@strPhoneNumber			AS VARCHAR(255)
	,@strEmail					AS VARCHAR(255)
	,@strPassengerLoginID		AS VARCHAR(255)
	,@strPassengerPassword		AS VARCHAR(255)
	,@dtmPassengerDateOfBirth	AS Datetime 

AS
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	Update TPassengers
	SET strFirstName	=	@strFirstName,	
		strLastName		=	@strLastName,
		strAddress		=	@strAddress,
		strCity			=	@strCity,
		intStateID		=	@intState,
		strZip			=	@strZip,
		strPhoneNumber  =	@strPhoneNumber,
		strEmail		=	@strEmail,
		strPassengerLoginID = @strPassengerLoginID,
		strPassengerPassword = @strPassengerPassword,
		dtmPassengerDateOfBirth = @dtmPassengerDateOfBirth
	WHERE
		intPassengerID = @intPassengerID
COMMIT TRANSACTION
GO

GO
CREATE PROCEDURE uspDeletePilot
	@intPilotID as integer
AS
SET XACT_ABORT ON
BEGIN TRANSACTION
	DELETE FROM 
		TPilotFlights
	WHERE
		TPilotFlights.intPilotID = @intPilotID;

	DELETE FROM
		TPilots
	WHERE
		TPilots.intPilotID = @intPilotID

COMMIT TRANSACTION
GO

-- --------------------------------------------------------------------------------
--	Stored Procs for Final Project
-- --------------------------------------------------------------------------------

GO
CREATE PROCEDURE uspAddPilot
     @intPilotID				AS INTEGER OUTPUT
	,@intEmployeeID				AS INTEGER OUTPUT
    ,@strFirstName				AS VARCHAR(255)
    ,@strLastName				AS VARCHAR(255)
    ,@strEmployeeID				AS VARCHAR(255)
    ,@dtmDateOfHire				AS DATETIME 
    ,@dtmDateOfTermination		AS DATETIME 
    ,@dtmDateOfLicense			AS DATETIME 
	,@intPilotRoleID			AS INTEGER
	,@strEmployeeLoginID		AS VARCHAR(255)
	,@strEmployeePassword	    AS VARCHAR(255)
				
    
       
AS
SET XACT_ABORT ON --terminate and rollback if any errors
BEGIN TRANSACTION
    SELECT @intEmployeeID = MAX(intEmployeeID) + 1 
    FROM TEmployees(TABLOCKX) -- lock table until end of transaction
    -- default to 1 if table is empty
    SELECT @intEmployeeID = COALESCE(@intEmployeeID, 1)

    INSERT INTO TEmployees( intEmployeeID, strEmployeeLoginID, strEmployeePassword, intEmployeeRoleID)
    VALUES (@intEmployeeID, @strEmployeeLoginID, @strEmployeePassword, 3)

	SELECT @intPilotID = MAX(intPilotID) + 1 
    FROM TPilots(TABLOCKX) -- lock table until end of transaction
    -- default to 1 if table is empty
    SELECT @intPilotID = COALESCE(@intPilotID, 1)

	INSERT INTO TPilots ( intPilotID, strFirstName, strLastName, strEmployeeID, dtmDateofHire, dtmDateofTermination, dtmDateofLicense, intPilotRoleID, intEmployeeID)
    VALUES (@intPilotID, @strFirstName, @strLastName, @strEmployeeID,  @dtmDateOfHire, @dtmDateOfTermination, @dtmDateOfLicense, @intPilotRoleID, @intEmployeeID)
	

COMMIT TRANSACTION
GO

GO
CREATE PROCEDURE uspUpdatePilot
	 @intPilotID				AS INTEGER OUTPUT
    ,@strFirstName				AS VARCHAR(255)
    ,@strLastName				AS VARCHAR(255)
    ,@strEmployeeID				AS VARCHAR(255)
    ,@dtmDateOfHire				AS DATETIME 
    ,@dtmDateOfTermination		AS DATETIME 
    ,@dtmDateOfLicense			AS DATETIME
	,@intPilotRoleID			AS INTEGER
	,@intEmployeeID				AS INTEGER
	,@strEmployeeLoginID		AS VARCHAR(255)
	,@strEmployeePassword	    AS VARCHAR(255)

AS
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	Update TPilots
	SET strFirstName	=	@strFirstName,	
		strLastName		=	@strLastName,
		strEmployeeID		=	@strEmployeeID,
		dtmDateOfHire			=	@dtmDateOfHire,
		dtmDateOfTermination		=	@dtmDateOfTermination,
		dtmDateOfLicense			=	@dtmDateOfLicense,
		intPilotRoleID  =	@intPilotRoleID
	WHERE
		intPilotID = @intPilotID

	UPDATE TEmployees
	SET	 strEmployeeLoginID = @strEmployeeLoginID,
		 strEmployeePassword = @strEmployeePassword
	WHERE 
		intEmployeeID = @intEmployeeID


COMMIT TRANSACTION
GO

GO
CREATE PROCEDURE uspAddAttendant
     @intAttendantID				AS INTEGER OUTPUT
	,@intEmployeeID				AS INTEGER OUTPUT
    ,@strFirstName				AS VARCHAR(255)
    ,@strLastName				AS VARCHAR(255)
    ,@strEmployeeID				AS VARCHAR(255)
    ,@dtmDateOfHire				AS DATETIME 
    ,@dtmDateOfTermination		AS DATETIME 
	,@strEmployeeLoginID		AS VARCHAR(255)
	,@strEmployeePassword	    AS VARCHAR(255)
				
    
       
AS
SET XACT_ABORT ON --terminate and rollback if any errors
BEGIN TRANSACTION
    SELECT @intEmployeeID = MAX(intEmployeeID) + 1 
    FROM TEmployees(TABLOCKX) -- lock table until end of transaction
    -- default to 1 if table is empty
    SELECT @intEmployeeID = COALESCE(@intEmployeeID, 1)

    INSERT INTO TEmployees( intEmployeeID, strEmployeeLoginID, strEmployeePassword, intEmployeeRoleID)
    VALUES (@intEmployeeID, @strEmployeeLoginID, @strEmployeePassword, 2)

	SELECT @intAttendantID = MAX(intAttendantID) + 1 
    FROM TAttendants(TABLOCKX) -- lock table until end of transaction
    -- default to 1 if table is empty
    SELECT @intAttendantID = COALESCE(@intAttendantID, 1)

	INSERT INTO TAttendants ( intAttendantID, strFirstName, strLastName, strEmployeeID, dtmDateofHire, dtmDateofTermination, intEmployeeID)
    VALUES (@intAttendantID, @strFirstName, @strLastName, @strEmployeeID,  @dtmDateOfHire, @dtmDateOfTermination, @intEmployeeID)
	

COMMIT TRANSACTION
GO

GO
CREATE PROCEDURE uspUpdateAttendant
	 @intAttendantID			AS INTEGER OUTPUT
    ,@strFirstName				AS VARCHAR(255)
    ,@strLastName				AS VARCHAR(255)
    ,@strEmployeeID				AS VARCHAR(255)
    ,@dtmDateOfHire				AS DATETIME 
    ,@dtmDateOfTermination		AS DATETIME
	,@intEmployeeID				AS INTEGER
	,@strEmployeeLoginID		AS VARCHAR(255)
	,@strEmployeePassword	    AS VARCHAR(255)

AS
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	Update TAttendants
	SET strFirstName	=	@strFirstName,	
		strLastName		=	@strLastName,
		strEmployeeID		=	@strEmployeeID,
		dtmDateOfHire			=	@dtmDateOfHire,
		dtmDateOfTermination		=	@dtmDateOfTermination
	WHERE
		intAttendantID = @intAttendantID

	UPDATE TEmployees
	SET	 strEmployeeLoginID = @strEmployeeLoginID,
		 strEmployeePassword = @strEmployeePassword
	WHERE 
		intEmployeeID = @intEmployeeID


COMMIT TRANSACTION
GO

GO
CREATE PROCEDURE uspAddFutureFlight
	@intFlightID AS INTEGER OUTPUT
   ,@dtmFlightDate as datetime
   ,@strFlightNumber as VARCHAR (255)
   ,@dtmTimeOfDeparture as datetime
   ,@dtmTimeOfLanding as datetime
   ,@intFromAirportID as integer
   ,@intToAirportID as integer
   ,@intMilesFlown as integer
   ,@intPlaneID as integer

AS
SET XACT_ABORT ON
BEGIN TRANSACTION

SELECT @intFlightID = MAX(intFlightID) + 1 
FROM TFlights(TABLOCKX) -- lock table until end of transaction
-- default to 1 if table is empty
SELECT @intFlightID = COALESCE(@intFlightID, 1)

INSERT INTO TFlights(intFlightID, dtmFlightDate, strFlightNumber,  dtmTimeofDeparture, dtmTimeOfLanding, intFromAirportID, intToAirportID,intMilesFlown, intPlaneID)
VALUES (@intFlightID, @dtmFlightDate, @strFlightNumber, @dtmTimeOfDeparture, @dtmTimeOfLanding, @intFromAirportID, @intToAirportID, @intMilesFlown, @intPlaneID)

COMMIT TRANSACTION
GO

GO
CREATE PROCEDURE uspFlightPassengerCount
@intFlightID as integer
AS
BEGIN
SELECT
COUNT(TFlightPassengers.intPassengerID) as PassengerCount
FROM
TFlights LEFT JOIN TFlightPassengers 
on TFlights.intFlightID = TFlightPassengers.intFlightID 
AND TFlights.intFlightID = @intFlightID
AND TFlightPassengers.strSeat NOT IN (SELECT TFlightPassengers.strSeat
															    FROM	TFlightPassengers
															    WHERE strSeat = 'Designated')

END
GO
 
GO
CREATE PROCEDURE uspFlightInfo
@intFlightID as integer
AS
BEGIN
SELECT
TFlights.intFlightID
,intMilesFlown
,strPlaneType
,intToAirportID
FROM

TFlights JOIN TPlanes
on TFlights.intPlaneID = TPlanes.intPlaneID

JOIN TPlaneTypes
on TPlaneTypes.intPlaneTypeID = TPlanes.intPlaneTypeID
WHERE 
TFlights.intFlightID = @intFlightID
END
GO

GO
CREATE PROCEDURE uspPassengerPastFlightCount
@intPassengerID AS INTEGER
AS
BEGIN
SELECT
COUNT(TFlightPassengers.intFlightID) as FlightCount
FROM
TFlightPassengers
WHERE
TFlightPassengers.intPassengerID = @intPassengerID
END
GO

GO
CREATE PROCEDURE uspPassengerBDay
@intPassengerID as integer
AS
BEGIN
SELECT
dtmPassengerDateOfBirth
FROM
TPassengers
WHERE
TPassengers.intPassengerID = @intPassengerID
END
GO


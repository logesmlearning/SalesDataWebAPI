# SalesDataWebAPI


MY APPROACHES FOR IMPLEMENTATION: 

	1)Design the Schema for Sales Model 
		 . Add Data Annotations ( Required , MaximumLength , Precision)
		 . Design the Schema Relevant DataTypes.
	   
           Purpose of schema : for storing sales details and further we can track and retrieve sales details.

	2) After design the db schema  
           
		Install Nuget Packages:   Microsoft.EntityFrameworkCore,  Microsoft.EntityFrameworkCore.SqlServer and Microsoft.EntityFrameworkCore.Tools

                These packages must need to install: because it can help to connecting database and Adding Tables to our db and querying the data for retrieving purpose.

	3) Align the Folder Structures for clean architecture.

	4) Implement DbContext for connecting DB  and specify app settings where our data store.

	5) Program.cs =  Register the db connectionstring

	6)Migration and update the table to our DataBase




2) My approaches for Load the CSV data to DB:

        1) create post api endpoint for get file from user 
                 validations: Null check , filelength check   and is uploaded file is a correct csv extensions  [extension validate]

                 call the service method inside this method

		 1)  check files valid
    
                 2) readalllines using readlinealllinesaync  so it will converted in to lines
 		 3) Sepration the comma wise and parts
        	 4) assign empty list
                 5) for each loop put and iterating the each lines & parts
		 6)  validations also handle each column wise
                 7) create one list of objects 
                 8) once end of the for loop completed 


                 9) add ef core transactions ( commit async , if fail rollback async)
                10) using addrange(sales)  for bulk updating to db 
                11) if anyone failed totally roll back or not failed commit

4) For refreshing the csv

       		1) Create endpoint and same file upload process & validations
        	2) add a try catch block and 
        	3)  add ef core tanscations
		4) First using efcore batch remove (Removerange) 
        	5)  again the our data load service (LoadCSVDatatoDB)  - for Reusability for service
        	6) one done commit transaction and send respective response to controller

  for periodic refresh implementation :  service broker we can use


4) Resftul API's


1) total revenue
         QuantitySold UnitPrice, Discount.

	 ->Quantitysold * UnitPrice - Discount
          
	 Using LINQ sumasync(Quantitysold * UnitPrice - Discount)


2)
           

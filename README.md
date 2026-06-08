[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/Ka9mQtud)

The design patterns implemented my project include the repository pattern, factory pattern and the observer pattern. 

Repository Pattern: This sits between my database and my service files. It performs all CRUD operations for contract, client and servicerequest. My services call these repository methods when creating, updating, reading or deleting from the database 

Factory Pattern: I declared a contractFactory method that accepts the different fields of the contract, validates all these fields are correct and then returns a new contract object that i then save using my service which calls the repository 

Observer Pattern: Observer pattern was used to observe when the status of a contract was updated. If it was updated to expired or on hold then it automatically set the service request to blocked while also blocking the creation of new service requests for the contract if its status is set to blocked or expired.  I also implemented signalr to automatically send a message to the user everytime a contracts status was changed.

TO RUN PROJECT:
LOGIN PAGE-
Username: admin
Password: password123

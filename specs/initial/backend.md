# TODO list backend requirements

## Technology
- ASP.NET Core with supporting Blazor components
- data is stored in .json file as database
- use FluentValidation for validation
- use serilog as a logger
    - it should store logs in files
    - show logs in console as well to avoid checking all logs
    - format: [date in format dd-MM hh:mm:ss.sss] | [level] | [message]

## Architecture
This application should be MVC. All operations should be made using services. Do not do any job in controllers only.

## Data presentation
- data should be transferred as json objects
- main entity should contain next fields:
    - id. integer field
    - date of creation. datetime
    - date of modification. datetime
    - title. string
    - description. string
    - state. string, but enum in code (Todo, InProgress, Done)

## Functionality
Backend maintains all CRUD operations. Restrictions:
- date of modification is updated only when record is being updated
- when record is added, date of modification should be empty to show the record has been just created
- on GET we return all sticknotes to user. single record GET is not expected
    - GET returns a json object containing an array of objects with next signature:
        - {id, title, description, created_date, updated_date, state}

## Validation
- title length <= 50 and > 0
- description length <= 200 and >= 0
- if record is being added, all fields except header should be empty, since they are set on backend side
- description and header are allowed to be updated only when state is Todo

## Consideration
- currently this is single user application, so any high load solutions are not mandatory here
- all validation messages should be user-friendly and not technical
# TODO list frontend requirements

## Technology
- Blazor components

## Data schema
- there is a json object containing an array of objects:
    - {id, title, description, created_date, updated_date, state}

## Functionality
- a single page is TODO dashboard
- user should be able to see their todo sticknotes
    - they are sorted in chronometric order from newest to oldest as they modified
    - we expect null as modified date (which means this is newest). in this case, sort notes by created date. 
- there are three columns:
    - TODO: initial state. sticknotes here are supposed to be a job which is not started yet but planned
    - In Progress: job has been started
    - Done: job is finished
- user should be able to move sticknotes in "drag-and-drop" way
- user should be able to move sticknote in both directions, for example, from TODO to In Progress or from Done to In Progress
- user are not allowed to move sticknote right to edge states. for example, sticknote **should not** be able to be moved from TODO to Done or visa versa
- each sticknote should have Delete button (X icon)
- there is a button "Add TODO" at the top of the page
    - when clicked, a new sticknote appears on TODO columns on the top
        - it has textbox on header for title and textarea for description. also, there is a button "Save"
            - both header and description have max length limit shown to user
                - header: 50 characters
                - description: 200 characters
                - there is an indicator showing how much length is left in next way: [current length]/[limit]. for example, 20/50
                    - when user is trying to get out of limit, indicator gets red and new character doesn't appear
                - user is not allowed to save sticknotes if header is empty. empty description is expected
            - Save button should be a okay icon with green color
                - when user clicks the button, sticknote is saved
        - when user clicks out of new sticknote area, they should be prompted "Do you want to revert current changes?". 
            - Prompt box should have next buttons:
                - Yes. It will revert all changes made and a sticknote is deleted
                - Keep working. Message box disappear, and user can continue to work on sticknote
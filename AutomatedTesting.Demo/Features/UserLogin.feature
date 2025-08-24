Feature: User Login and Dashboard Access
  In order to use the application
  As a registered user
  I want to log in via API and UI

  Background:
    Given the API is running
    And the UI is available

  Scenario: Successful login with valid user
    Given a new user is created
    When the user logs in via the API
    Then the API should return 200 OK
    And the UI should display the dashboard with the user’s name

  Scenario: Failed login with wrong password
    Given a new user is created
    When the user attempts login with wrong password
    Then the API should return 401 Unauthorized
    And the UI should display an error message "Invalid credentials"
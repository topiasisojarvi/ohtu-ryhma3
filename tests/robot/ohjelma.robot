
*** Settings ***
Library    Process

*** Variables ***
${APP_DIR}    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0

*** Test Cases ***
Ohjelma kaynnistyy ja nayttaa valikon
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=L
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Ohjelma käynnistyy
    Should Contain    ${tulos.stdout}    Valitse toiminto

L valinta nayttaa nahteet
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=L
    ...    cwd=${APP_DIR}

    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    No Silver Bullet
    Should Contain    ${tulos.stdout}    Refactoring
    Should Not Contain    ${tulos.stdout}    |

M valinta nayttaa muokattavat lahteet
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=M
    ...    cwd=${APP_DIR}

    Should Contain    ${tulos.stdout}    Valitse muokattavan lähteen ID:
    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    Annettua ID:tä ei löytynyt.

P valinta nayttaa poistettavat lahteet
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=P
    ...    cwd=${APP_DIR}

    Should Contain    ${tulos.stdout}    Valitse poistettava lähde:

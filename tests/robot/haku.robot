
*** Settings ***
Library    Process

*** Variables ***
${APP_DIR}    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0

*** Test Cases ***
Lahteiden Lukeminen Tulostaa Lahteet
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=L
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    No Silver Bullet
    Should Contain    ${tulos.stdout}    Refactoring

"|" Eivat Nay Tulosteessa
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=L
    ...    cwd=${APP_DIR}

    Should Not Contain    ${tulos.stdout}    |

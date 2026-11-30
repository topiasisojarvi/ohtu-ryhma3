
*** Settings ***
Library    Process

*** Variables ***
${APP_DIR}    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0

*** Test Cases ***
Lahteiden lukeminen tulostaa lahteet
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=L
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    No Silver Bullet
    Should Contain    ${tulos.stdout}    Refactoring

"|" Eivat näy tulosteessa
    ${tulos}=    Run Process
    ...    dotnet
    ...    miniproji.dll
    ...    stdin=L
    ...    cwd=${APP_DIR}

    Should Not Contain    ${tulos.stdout}    |

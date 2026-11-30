
*** Settings ***
Library    Process
Library    OperatingSystem

Test Setup    Valmistele Testiymparisto

*** Variables ***
${TEST_ROOT}    ${OUTPUT DIR}${/}robot-test-run
${APP_DIR}      ${TEST_ROOT}${/}src${/}bin${/}Debug${/}net11.0
${DATA_DIR}     ${TEST_ROOT}${/}data
${DATA_FILE}    ${DATA_DIR}${/}lahteet.txt

*** Test Cases ***
Lahteen Lisaaminen Onnistuu
    ${syote}=    Set Variable
    ...    ${\n}1${\n}Robot-testikirja${\n}Testitekija${\n}${\n}2024${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    ID: 2

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Robot-testikirja|Testitekija|2024

Uusi Lahde Saa Seuraavan IDn
    ${syote}=    Set Variable
    ...    ${\n}1${\n}Toinen testikirja${\n}Toinen tekija${\n}${\n}2023${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    ID: 2

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Toinen testikirja|Toinen tekija|2023

*** Keywords ***
Valmistele Testiymparisto
    ${dll}=    Normalize Path
    ...    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0${/}miniproji.dll
    Set Suite Variable    ${DLL}    ${dll}

    File Should Exist    ${DLL}

    Create Directory    ${APP_DIR}
    Create Directory    ${DATA_DIR}

    Create File    ${DATA_FILE}
    ...    1|Kirja|Vanha kirja|Vanha tekija|2020${\n}

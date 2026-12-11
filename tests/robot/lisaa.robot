*** Settings ***
Library    Process
Library    OperatingSystem

Test Setup    Valmistele testiymparisto

*** Variables ***
${TEST_ROOT}    ${OUTPUT DIR}${/}robot-test-run
${APP_DIR}      ${TEST_ROOT}${/}src${/}bin${/}Debug${/}net11.0
${DATA_DIR}     ${TEST_ROOT}${/}data
${DATA_FILE}    ${DATA_DIR}${/}lahteet.txt

*** Test Cases ***
Lahteen lisaaminen onnistuu
    ${syote}=    Set Variable
    ...    ${\n}1${\n}Robot-testikirja${\n}Testitekija${\n}${\n}2024${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    ID: 2

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Robot-testikirja|Testitekija|2024

Uusi lahde saa seuraavan IDn
    ${syote}=    Set Variable
    ...    ${\n}1${\n}Toinen testikirja${\n}Toinen tekija${\n}${\n}2023${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    ID: 2

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Toinen testikirja|Toinen tekija|2023

Usean tekijan lisaaminen onnistuu
    ${syote}=    Set Variable
    ...    ${\n}1${\n}Usean tekijan kirja${\n}Matti Meikalainen${\n}Liisa Virtanen${\n}${\n}2024${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Usean tekijan kirja|Matti Meikalainen, Liisa Virtanen|2024

DOI-lahteen lisaaminen onnistuu
    ${syote}=    Set Variable
    ...    ${\n}2${\n}10.1038/nature12373${\n}${\n}t${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|

*** Keywords ***
Valmistele testiymparisto
    ${dll}=    Normalize Path
    ...    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0${/}miniproji.dll
    Set Suite Variable    ${DLL}    ${dll}

    File Should Exist    ${DLL}

    Remove Directory    ${TEST_ROOT}    recursive
    Create Directory    ${APP_DIR}
    Create Directory    ${DATA_DIR}

    Create File    ${DATA_FILE}
    ...    1|Kirja|Vanha kirja|Vanha tekija|2020|${\n}
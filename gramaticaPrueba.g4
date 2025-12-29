grammar gramaticaPrueba;

options {        
    language=CSharp2; 
} 

programa:    inicio proposiciones fin; 

inicio     :    ID 'START' NUM | proposicion; 

fin    :   'END' entrada?;

entrada    :    ID | N; 

proposiciones  : proposicion+; 

proposicion    : instruccion | directiva ; 

instruccion:    etiqueta opinstruccion; 

directiva:    etiqueta tipodirectiva operadirectiva; 

tipodirectiva:    'RESB' | 'WORD' | 'BYTE' | 'BASE' | 'RESW'; 

etiqueta:    ID? | N?; 

opinstruccion:    formato | N; 

formato    :    format1 | format2 | format3 | format4; 

format1    :    CODOP; 

format2    :    CODOP NUM | CODOP REG | CODOP REG ',' REG | CODOP REG ',' NUM | CODOP REG ',' 'X'; 

format3    :    simple3 | indirecto3 | inmediato3; 

format4    :    '+' format3; 

indexado	:	CODOP NUM| N;

simple3    :    CODOP ID | CODOP NUM | CODOP NUM ',' 'X' | CODOP ID ',' 'X'; 

indirecto3:    CODOP '@' NUM | CODOP '@' ID; 

inmediato3:    CODOP '#' NUM | CODOP '#' ID; 

operadirectiva:    NUM | numhex | caracter | ID; 

opform1: 'NORM' | 'FLOAT' | 'SIO' | 'FIX' | 'TIO' | 'HIO'; 

opform2: ('TIXR'|'CLEAR') REG | 
  ('MULR'|'ADDR'|'DIVR'|'SUBR'|'COMPR'|'RMO') REG ',' REG | 
  ('SHIFTR'|'SHIFTL') REG ',' N | 'SVC' N; 

opform3: ('WD' | 'JEQ' | 'SSK' | 'SUBF' | 'ADD' | 'OR' | 'MUL' | 'COMP' | 
   'COMPF' | 'DIV' | 'DIVF' | 'JSUB' | 'JGT' | 'LDF' | 'LDA' | 'LDB' | 'LDCH' | 
   'LDS' | 'LDT' | 'LDL' | 'LDX' | 'LPS' | 'J' | 'JLT' | 'RD' | 'STB' | 
   'STA' | 'STCH' | 'STF' | 'STSW' | 'STT' | 'STX' | 'STL' | 'STI' | 'MULF' | 
   'TIX' | 'TIO' | 'SUB' | 'RSUB' | 'STB' | 'TIX') especialmodo | 'RSUB'; 

CODOP : 'SUBR' | 'JLT' | 'LDA' | 'COMPR' | 'COMP' | 'STT' | 'ADD' | 'RSUB' | 
  'SVC' | 'JEQ' | 'JGT' | 'LDB' | 'STA' | 'STB' | 'SHIFTR' | 'TIX' | 
  'STF' | 'ADDF' | 'CLEAR' | 'DIVR' | 'DIV' | 'MUL' | 'TIXR' | 'JSUB' | 
  'WD' | 'SUB' | 'STSW' | 'STCH' | 'COMPF' | 'LDF' | 'MULR' | 'LDS' | 
  'RMO' | 'STL' | 'SSK' | 'SUBF' | 'SHIFTL' | 'RD' | 'OR' | 'STX' | 
  'STI' | 'LDT' | 'LPS' | 'STB' | 'TIX' | 'MULF' | 'TIO';

especialmodo:  
     ; //esto debido a que RSUB no necesita parametros

REG            : 'A'|'X'|'L'|'B'|'S'|'T'|'F'|'CP'|'PC'|'SW'; 

NUM            : ('0'..'9')+ | ('0'..'9'|'A'..'F')+('h'|'H'); 

caracter       : 'C\'' ID '\''; 

numhex       : 'X\'' NUM '\''; 

ID             : ('a'..'z'|'A'..'Z')('a'..'z'|'A'..'Z'|'0'..'9')*; 

N: ('1'..'9') | '1' ('0'..'6'); 

FINL  : '\n'; 

WS : [ \t\r\n]+ -> skip; // Ignorar espacios en blanco y nuevas l neas


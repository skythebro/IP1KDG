Œ
aC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Util\MediaType.cs
	namespace 	
Phygital
 
. 
Domain 
; 
public 
enum 
	MediaType 
{ 
None 
=	 

$num 
, 
Image 	
,	 

Video 	
,	 

Audio 	
,	 

Gif		 
}

 ©
]C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Util\Media.cs
	namespace 	
Phygital
 
. 
Domain 
; 
public 
class 
Media 
{ 
private 
	MediaType 
_type 
; 
private 
string 
_source 
; 
} ∫
]C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Users\User.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Users 
;  
public 
class 
User 
: 
IdentityUser  
{ 
public 

User 
( 
) 
{ 
} 
} €
hC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Users\PlatformManager.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Users 
;  
public 
class 
PlatformManager 
: 
IdentityUser +
{ 
public 

PlatformManager 
( 
) 
{ 
} 
} √
`C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Users\Manager.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Users 
;  
public 
class 
Manager 
: 
IdentityUser #
{ 
public		 

Manager		 
(		 
)		 
{		 
}		 
}

 Ω
^C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Users\Guide.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Users 
;  
public 
class 
Guide 
: 
IdentityUser !
{ 
public 

Guide 
( 
) 
{ 
} 
} Ô
_C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Themes\Theme.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Themes  
;  !
public 
class 
Theme 
{ 
[		 
Key		 
]		 	
public

 

int

 
_id

 
{

 
get

 
;

 
set

 
;

 
}

  
public 

string 
_name 
{ 
get 
; 
set "
;" #
}$ %
public 

string 
_description 
{  
get! $
;$ %
set& )
;) *
}+ ,
public 

bool 
_state 
{ 
get 
; 
set !
;! "
}# $
public 

ICollection 
< 
SubTheme 
>  
	SubThemes! *
{+ ,
get- 0
;0 1
set2 5
;5 6
}7 8
public 

Theme 
( 
string 
name 
, 
string $
description% 0
,0 1
bool2 6
state7 <
)< =
{ 
_name 
= 
name 
; 
_description 
= 
description "
;" #
_state 
= 
state 
; 
} 
} á!
bC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Themes\SubTheme.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Projects "
;" #
public 
class 
SubTheme 
{ 
[		 
Key		 
]		 	
public		
 
int		 
_id		 
{		 
get		 
;		 
set		  #
;		# $
}		% &
public

 

string

 
_name

 
{

 
get

 
;

 
set

 "
;

" #
}

$ %
public 

string 
_description 
{  
get! $
;$ %
set& )
;) *
}+ ,
public 

string 
_content 
{ 
get  
;  !
set" %
;% &
}' (
public 

Theme 
Theme 
{ 
get 
; 
set !
;! "
}# $
public 

int 
ThemeId 
{ 
get 
; 
set !
;! "
}# $
private 
List 
< 
Flow 
> 
_subThemeFlows %
;% &
public 

List 
< 
Flow 
> 
subThemeFlows #
{ 
get 
{ 
return 
_subThemeFlows #
;# $
}% &
set 
{ 
_subThemeFlows 
= 
value $
;$ %
}& '
} 
public 

SubTheme 
( 
string 
name 
,  
string! '
description( 3
,3 4
string5 ;
content< C
,C D
ThemeE J
themeK P
)P Q
{ 
_name 
= 
name 
; 
_description 
= 
description "
;" #
_content 
= 
content 
; 
Theme 
= 
theme 
; 
subThemeFlows 
= 
new 
List  
<  !
Flow! %
>% &
(& '
)' (
;( )
} 
public!! 

SubTheme!! 
(!! 
)!! 
{"" 
subThemeFlows## 
=## 
new## 
List##  
<##  !
Flow##! %
>##% &
(##& '
)##' (
;##( )
}$$ 
public&& 

string&& 
GetName&& 
(&& 
)&& 
=>&& 
_name&& $
;&&$ %
public(( 

string(( 
GetDescription((  
(((  !
)((! "
=>((# %
_description((& 2
;((2 3
public** 

string** 

GetContent** 
(** 
)** 
=>** !
_content**" *
;*** +
public-- 

List-- 
<-- 
Flow-- 
>-- 
GetSubThemeFlows-- &
(--& '
)--' (
{.. 
return// 
subThemeFlows// 
;// 
}00 
public22 

bool22 
IsAnyFlowActive22 
(22  
)22  !
{33 
return44 
subThemeFlows44 
.44 
Exists44 #
(44# $
f44$ %
=>44& (
f44) *
.44* +
	GetStatus44+ 4
(444 5
)445 6
==447 9

StatusType44: D
.44D E
Active44E K
)44K L
;44L M
}55 
public77 

void77 
AddFlow77 
(77 
Flow77 
flow77 !
)77! "
{88 
subThemeFlows99 
.99 
Add99 
(99 
flow99 
)99 
;99  
}:: 
};; ’
eC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Posts\ReactionType.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Posts 
;  
public 
enum 
ReactionType 
{ 
None 
=	 

$num 
, 
Emoji 	
,	 

Like 
, 	
Vote 
}		 Ÿ
eC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Posts\ReactionPost.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Posts 
;  
public 
class 
ReactionPost 
{ 
private 
string 
_text 
{ 
get 
; 
set  #
;# $
}% &
} ê
aC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Posts\Reaction.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Posts 
;  
public 
class 
Reaction 
{ 
private 
ReactionType 
_reactionType &
;& '
} ‚
hC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Platforms\SubPlatform.cs
	namespace 	
Phygital
 
. 
Domain 
. 
	Platforms #
;# $
public 
class 
SubPlatform 
{ 
private 
string 
_name 
; 
private 
string 
_description 
;  
} ¥
jC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Platforms\PlatformStyle.cs
	namespace 	
Phygital
 
. 
Domain 
. 
	Platforms #
;# $
public 
class 
PlatformStyle 
{ 
private 
Media 
_logo 
; 
private 
string 
_backgroundColor #
;# $
private 
string 
_font 
; 
} ‹
eC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Platforms\Platform.cs
	namespace 	
Phygital
 
. 
Domain 
. 
	Platforms #
;# $
public 
class 
Platform 
{ 
private 
string 
_name 
; 
private 
string 
_description 
;  
} ◊
cC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\StatusType.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public 
enum 

StatusType 
{ 
None 
=	 

$num 
, 
Inactive 
, 
Active 

,
 
Draft 	
}		 Ü#
tC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\ParticipationQuestionAnswer.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public 
class '
ParticipationQuestionAnswer (
{ 
[		 
Key		 
]		 	
public

 

int

 
_id

 
{

 
get

 
;

 
set

 
;

 
}

  
public 

int 
ParticipationId 
{  
get! $
;$ %
set& )
;) *
}+ ,
public 

int 

QuestionId 
{ 
get 
;  
set! $
;$ %
}& '
public 

Participation 
Participation &
{' (
get) ,
;, -
set. 1
;1 2
}3 4
public 

Question 
Question 
{ 
get "
;" #
set$ '
;' (
}) *
[ 
	NotMapped 
] 
public 

IEnumerable 
< -
!ParticipationQuestionAnswerOption 8
>8 9.
"ParticipationQuestionAnswerOptions: \
{] ^
get_ b
;b c
setd g
;g h
}i j
public 

String 
OpenQuestionAnswer $
{% &
get' *
;* +
set, /
;/ 0
}1 2
public 
'
ParticipationQuestionAnswer &
(& '
)' (
{ .
"ParticipationQuestionAnswerOptions *
=+ ,
new- 0
List1 5
<5 6-
!ParticipationQuestionAnswerOption6 W
>W X
(X Y
)Y Z
;Z [
} 
public 

Participation 
GetParticipation )
=>* ,
Participation- :
;: ;
public 

void 
SetParticipation  
(  !
Participation! .
participation/ <
)< =
{ 
Participation 
= 
participation %
;% &
} 
public!! 

Question!! 
GetQuestion!! 
=>!!  "
Question!!# +
;!!+ ,
public## 

void## 
SetQuestion## 
(## 
Question## $
question##% -
)##- .
{$$ 
Question%% 
=%% 
question%% 
;%% 
}&& 
public(( 

IEnumerable(( 
<(( -
!ParticipationQuestionAnswerOption(( 8
>((8 9
GetAnswerOptions((: J
=>((K M.
"ParticipationQuestionAnswerOptions((N p
;((p q
public** 

void** 
SetAnswerOptions**  
(**  !
List**! %
<**% &-
!ParticipationQuestionAnswerOption**& G
>**G H
answerOptions**I V
)**V W
{++ .
"ParticipationQuestionAnswerOptions,, *
=,,+ ,
answerOptions,,- :
;,,: ;
}-- 
public// 

void// 
AddAnswerOption// 
(//  -
!ParticipationQuestionAnswerOption//  A
answerOption//B N
)//N O
{00 
List11 
<11 -
!ParticipationQuestionAnswerOption11 .
>11. /
answerOptionsList110 A
=11B C.
"ParticipationQuestionAnswerOptions11D f
.11f g
ToList11g m
(11m n
)11n o
;11o p
answerOptionsList22 
.22 
Add22 
(22 
answerOption22 *
)22* +
;22+ ,.
"ParticipationQuestionAnswerOptions33 *
=33+ ,
answerOptionsList33- >
;33> ?
}44 
public66 

String66 !
GetOpenQuestionAnswer66 '
=>66( *
OpenQuestionAnswer66+ =
;66= >
public88 

void88 !
SetOpenQuestionAnswer88 %
(88% &
String88& ,
openQuestionAnswer88- ?
)88? @
{99 
OpenQuestionAnswer:: 
=:: 
openQuestionAnswer:: /
;::/ 0
};; 
}<< „

zC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\ParticipationQuestionAnswerOption.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public 
class -
!ParticipationQuestionAnswerOption .
{ 
[		 
Key		 
]		 	
public

 

int

 
_id

 
{

 
get

 
;

 
set

 
;

 
}

  
public 

int *
ParticipationQuestionAnswer_id -
{. /
get0 3
;3 4
set5 8
;8 9
}: ;
public 
'
ParticipationQuestionAnswer &'
ParticipationQuestionAnswer' B
{C D
getE H
;H I
setJ M
;M N
}O P
public 

int 
AnswerOptionId 
{ 
get  #
;# $
set% (
;( )
}* +
public 

AnswerOption 
AnswerOption $
{% &
get' *
;* +
set, /
;/ 0
}1 2
public 
-
!ParticipationQuestionAnswerOption ,
(, -
)- .
{ 
} 
} Œ
fC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\Participation.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public 
class 
Participation 
{		 
[

 
Key

 
]

 	
public 

int 
_id 
{ 
get 
; 
set 
; 
}  
public 

List 
< '
ParticipationQuestionAnswer +
>+ ,)
_participationQuestionAnswers- J
{K L
getM P
;P Q
setR U
;U V
}W X
public 

DateTime 
_timeStarted  
{! "
get# &
;& '
set( +
;+ ,
}- .
public 

DateTime 
_timeStopped  
{! "
get# &
;& '
set( +
;+ ,
}- .
public 

Participation 
( 
) 
{ )
_participationQuestionAnswers %
=& '
new( +
List, 0
<0 1'
ParticipationQuestionAnswer1 L
>L M
(M N
)N O
;O P
DateTime 
now 
= 
DateTime 
.  
Now  #
;# $
_timeStarted 
= 
new 
DateTime #
(# $
now$ '
.' (
Year( ,
,, -
now. 1
.1 2
Month2 7
,7 8
now9 <
.< =
Day= @
,@ A
nowB E
.E F
HourF J
,J K
nowL O
.O P
MinuteP V
,V W
nowX [
.[ \
Second\ b
)b c
;c d
} 
public 

List 
< '
ParticipationQuestionAnswer +
>+ ,

GetAnswers- 7
(7 8
)8 9
=>: <)
_participationQuestionAnswers= Z
;Z [
public 

void 
StopParticipation !
(! "
)" #
{ 
DateTime 
now 
= 
DateTime 
.  
Now  #
;# $
_timeStopped 
= 
new 
DateTime #
(# $
now$ '
.' (
Year( ,
,, -
now. 1
.1 2
Month2 7
,7 8
now9 <
.< =
Day= @
,@ A
nowB E
.E F
HourF J
,J K
nowL O
.O P
MinuteP V
,V W
nowX [
.[ \
Second\ b
)b c
;c d
} 
public 

void *
AddParticipationQuestionAnswer .
(/ 0'
ParticipationQuestionAnswer0 K'
participationQuestionAnswerL g
)g h
=>i k*
_participationQuestionAnswers	l â
.
â ä
Add
ä ç
(
ç é)
participationQuestionAnswer
é ©
)
© ™
;
™ ´
} ˚
bC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\NodeTypes.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public 
enum 
	NodeTypes 
{ 
None 
=	 

$num 
, 
Title 	
,	 

Information 
, 
Question 
, 
Note		 
}

 ˇ
cC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\LinearFlow.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public 
class 

LinearFlow 
: 
Flow 
{ 
public 


LinearFlow 
( 
string 
name !
,! "
string# )
description* 5
,5 6
string7 =
	createdBy> G
)G H
:I J
baseK O
(O P
nameP T
,T U
descriptionV a
,a b
	createdByc l
)l m
{ 
} 
}		 –
mC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\FlowComponents\Title.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
.  
FlowComponents  .
;. /
public 
class 
Title 
: 
Information  
{ 
public 

Title 
( 
string 
text 
) 
: 
base  $
($ %
text% )
)) *
{ 
} 
public		 

Title		 
(		 
)		 
{

 
} 
} ¬
tC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\FlowComponents\QuestionType.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
.  
FlowComponents  .
;. /
public 
enum 
QuestionType 
{ 
None 
=	 

$num 
, 
Open 
, 	
MultipleChoice 
, 
SingleChoice 
, 
Range		 	
}

 ı0
pC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\FlowComponents\Question.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
.  
FlowComponents  .
;. /
public 
class 
Question 
: 
FlowNode  
{ 
public 

new 
bool 
_active 
{ 
get !
;! "
set# &
;& '
}( )
public 

QuestionType 
_type 
{ 
get  #
;# $
set% (
;( )
}* +
public 

string 
	_question 
{ 
get !
;! "
set# &
;& '
}( )
public 

ICollection 
< 
AnswerOption #
># $
_answerNodes% 1
{2 3
get4 7
;7 8
set9 <
;< =
}> ?
public

 

Question

 
(

 
QuestionType

  
type

! %
,

% &
string

' -
question

. 6
)

6 7
{ 
SetQuestionType 
( 
type 
) 
; 
SetQuestionText 
( 
question  
)  !
;! "
} 
public 

Question 
( 
QuestionType  
type! %
)% &
{ 
SetQuestionType 
( 
type 
) 
; 
SetQuestionText 
( 
$str *
)* +
;+ ,
} 
public 

Question 
( 
ICollection 
<  
AnswerOption  ,
>, -
answerNodes. 9
)9 :
{ 
SetQuestionType 
( 
QuestionType $
.$ %
Open% )
)) *
;* +
SetQuestionText 
( 
$str *
)* +
;+ ,
_answerNodes 
= 
answerNodes "
;" #
} 
public 

Question 
( 
bool 
active 
,  
QuestionType! -
type. 2
,2 3
string4 :
question; C
,C D
ICollectionE P
<P Q
AnswerOptionQ ]
>] ^
answerNodes_ j
)j k
{ 
_active 
= 
active 
; 
_answerNodes   
=   
answerNodes   "
;  " #
SetQuestionType!! 
(!! 
type!! 
)!! 
;!! 
SetQuestionText"" 
("" 
question""  
)""  !
;""! "
}## 
public%% 

Question%% 
(%% 
)%% 
{&& 
}'' 
public)) 

bool)) 
IsActive)) 
()) 
))) 
=>)) 
_active)) %
;))% &
public++ 

void++ 
ToggleActivation++  
(++  !
)++! "
{,, 
_active-- 
=-- 
!-- 
_active-- 
;-- 
}.. 
public00 

int00 
GetOrder00 
(00 
)00 
=>00 
Order00 "
;00" #
public22 

void22 
SetOrder22 
(22 
int22 
newOrder22 %
)22% &
{33 
Order44 
=44 
newOrder44 
;44 
}55 
public77 

void77 
	AddAnswer77 
(77 
AnswerOption77 &
answerOption77' 3
)773 4
{88 
if99 

(99 
answerOption99 
==99 
null99  
)99  !
{:: 	
throw;; 
new;; !
ArgumentNullException;; +
(;;+ ,
nameof;;, 2
(;;2 3
answerOption;;3 ?
);;? @
,;;@ A
$str;;B `
);;` a
;;;a b
}<< 	
if>> 

(>> 
_answerNodes>> 
.>> 
Contains>> !
(>>! "
answerOption>>" .
)>>. /
)>>/ 0
{?? 	
throw@@ 
new@@ 
ArgumentException@@ '
(@@' (
$str@@( X
)@@X Y
;@@Y Z
}AA 	
_answerNodesCC 
.CC 
AddCC 
(CC 
answerOptionCC %
)CC% &
;CC& '
}DD 
publicGG 

ICollectionGG 
<GG 
AnswerOptionGG #
>GG# $
GetAnswerNodesGG% 3
(GG3 4
)GG4 5
{HH 
returnII 
_answerNodesII 
;II 
}JJ 
publicLL 

QuestionTypeLL 
GetQuestionTypeLL '
(LL' (
)LL( )
=>LL* ,
_typeLL- 2
;LL2 3
publicNN 

voidNN 
SetQuestionTypeNN 
(NN  
QuestionTypeNN  ,
newTypeNN- 4
)NN4 5
{OO 
_typePP 
=PP 
newTypePP 
;PP 
}QQ 
publicSS 

stringSS 
GetQuestionTextSS !
(SS! "
)SS" #
=>SS$ &
	_questionSS' 0
;SS0 1
publicUU 

voidUU 
SetQuestionTextUU 
(UU  
stringUU  &
newQuestionUU' 2
)UU2 3
{VV 
ifWW 

(WW 
stringWW 
.WW 
IsNullOrWhiteSpaceWW %
(WW% &
newQuestionWW& 1
)WW1 2
)WW2 3
{XX 	
throwYY 
newYY 
ArgumentExceptionYY '
(YY' (
$strYY( P
)YYP Q
;YYQ R
}ZZ 	
	_question\\ 
=\\ 
newQuestion\\ 
;\\  
}]] 
}^^ Ö
lC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\FlowComponents\Note.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
.  
FlowComponents  .
;. /
public 
class 
Note 
{ 
[ 
Key 
] 	
public		 

int		 
_id		 
{		 
get		 
;		 
set		 
;		 
}		  
public

 

string

 
_text

 
{

 
get

 
;

 
set

 "
;

" #
}

$ %
public 

DateTime 
_time 
{ 
get 
;  
set! $
;$ %
}& '
public 

FlowNode 
	_flowNode 
{ 
get  #
;# $
set% (
;( )
}* +
public 

int 

flowNodeId 
{ 
get 
;  
set! $
;$ %
}& '
public 

Guide 
guide 
{ 
get 
; 
set !
;! "
}# $
public 

string 
guideId 
{ 
get 
;  
set! $
;$ %
}& '
public 

Note 
( 
) 
{ 
} 
public 

Note 
( 
string 
text 
, 
DateTime %
time& *
)* +
{ 
_text 
= 
text 
; 
_time 
= 
time 
; 
} 
public 

string 
GetText 
( 
) 
{ 
return 
_text 
; 
}   
public"" 

DateTime"" 
GetTime"" 
("" 
)"" 
{## 
return$$ 
_time$$ 
;$$ 
}%% 
public'' 

void'' 
SetText'' 
('' 
string'' 
text'' #
)''# $
{(( 
_text)) 
=)) 
text)) 
;)) 
}** 
public,, 

void,, 
SetTime,, 
(,, 
DateTime,,  
time,,! %
),,% &
{-- 
_time.. 
=.. 
time.. 
;.. 
}// 
public11 

void11  
SetConnectedFlowNode11 $
(11$ %
FlowNode11% -
flowNode11. 6
)116 7
{22 
	_flowNode33 
=33 
flowNode33 
;33 
}44 
public66 

FlowNode66  
GetConnectedFlowNode66 (
(66( )
)66) *
{77 
return88 
	_flowNode88 
;88 
}99 
public;; 

void;; 
SetGuide;; 
(;; 
Guide;; 
guide;; $
);;$ %
{<< 
this== 
.== 
guide== 
=== 
guide== 
;== 
}>> 
public@@ 

Guide@@ 
GetGuide@@ 
(@@ 
)@@ 
{AA 
returnBB 
guideBB 
;BB 
}CC 
}HH ¸
sC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\FlowComponents\Information.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
.  
FlowComponents  .
;. /
public 
class 
Information 
: 
FlowNode #
{ 
public 

string 
_text 
{ 
get 
; 
set "
;" #
}$ %
public 

FlowNode 
	_nextNode 
{ 
get  #
;# $
set% (
;( )
}* +
public 

new 
bool 
_active 
{ 
get !
;! "
set# &
;& '
}( )
public 

int 
? 

NextNodeId 
{ 
get  
;  !
set" %
;% &
}' (
public

 

new

 
int

 
Order

 
{

 
get

 
;

 
set

  #
;

# $
}

% &
public 

Information 
( 
string 
text "
)" #
{ 
SetText 
( 
text 
) 
; 
} 
public 

Information 
( 
) 
{ 
} 
public 

string 
GetText 
( 
) 
=> 
_text $
;$ %
public 

void 
SetText 
( 
string 
newText &
)& '
{ 
_text 
= 
newText 
; 
} 
public 

FlowNode 
GetNextNode 
(  
)  !
=>" $
	_nextNode% .
;. /
public 

void 
SetNextNode 
( 
FlowNode $
nextNode% -
)- .
{   
	_nextNode!! 
=!! 
nextNode!! 
;!! 
}"" 
public$$ 

bool$$ 
IsActive$$ 
($$ 
)$$ 
=>$$ 
_active$$ %
;$$% &
public&& 

void&& 
ToggleActivation&&  
(&&  !
)&&! "
{'' 
_active(( 
=(( 
!(( 
_active(( 
;(( 
})) 
}** ‡
pC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\FlowComponents\FlowNode.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
.  
FlowComponents  .
;. /
[ 
Serializable 
] 
public 
abstract 
class 
FlowNode 
{ 
[ 
Key 
] 	
public 

int 
_id 
{ 
get 
; 
set 
; 
}  
public

 

bool

 
_active

 
{

 
get

 
;

 
set

 "
;

" #
}

$ %
public 

int 
Order 
{ 
get 
; 
set 
;  
}! "
public 

bool 
	FirstNode 
{ 
get 
;  
set! $
;$ %
}& '
public 

int 
FlowId 
{ 
get 
; 
set  
;  !
}" #
public 

Flow 
Flow 
{ 
get 
; 
set 
;  
}! "
	protected 
FlowNode 
( 
) 
{ 
} 
} Ó
tC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\FlowComponents\AnswerOption.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
.  
FlowComponents  .
;. /
public 
class 
AnswerOption 
{ 
[ 
Key 
] 	
public
 
int 
_id 
{ 
get 
; 
set  #
;# $
}% &
public 

string 
_text 
{ 
get 
; 
set "
;" #
}$ %
public

 

FlowNode

 
	_nextNode

 
{

 
get

  #
;

# $
set

% (
;

( )
}

* +
public 

int 
Question_id 
{ 
get  
;  !
set" %
;% &
}' (
public 

int 
? 

NextNodeId 
{ 
get  
;  !
set" %
;% &
}' (
public 

AnswerOption 
( 
string 
text #
,# $
FlowNode% -
nextNode. 6
)6 7
{ 
SetText 
( 
text 
) 
; 
	_nextNode 
= 
nextNode 
; 
} 
public 

AnswerOption 
( 
string 
text #
)# $
{ 
SetText 
( 
text 
) 
; 
} 
public 

AnswerOption 
( 
) 
{ 
} 
public 

string 
GetText 
( 
) 
=> 
_text $
;$ %
public!! 

void!! 
SetText!! 
(!! 
string!! 
newText!! &
)!!& '
{"" 
_text## 
=## 
newText## 
;## 
}$$ 
public&& 

FlowNode&& 
GetNextNode&& 
(&&  
)&&  !
=>&&" $
	_nextNode&&% .
;&&. /
public(( 

void(( 
SetNextNode(( 
((( 
FlowNode(( $
nextNode((% -
)((- .
{)) 
	_nextNode** 
=** 
nextNode** 
;** 
}++ 
},, ‰q
]C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\Flow.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public		 
abstract		 
class		 
Flow		 
{

 
[ 
Key 
] 	
public 

int 
_id 
{ 
get 
; 
set 
; 
}  
public 

string 
_name 
{ 
get 
; 
set "
;" #
}$ %
public 

string 
_description 
{  
get! $
;$ %
set& )
;) *
}+ ,
public 

string 

_createdBy 
{ 
get "
;" #
set$ '
;' (
}) *
public 

DateTime 

_createdOn 
{  
get! $
;$ %
set& )
;) *
}+ ,
public 


StatusType 
_status 
{ 
get  #
;# $
set% (
;( )
}* +
public 

bool 
_paused 
{ 
get 
; 
set "
;" #
}$ %
private 
List 
< 
Participation 
> 
_participants  -
=. /
new0 3
(3 4
)4 5
;5 6
public 

List 
< 
Participation 
> 
Participants +
{ 
get 
{ 
return 
_participants "
;" #
}$ %
set 
{ 
_participants 
= 
value #
;# $
}% &
} 
private 
List 
< 
FlowNode 
> 

_flowNodes %
=& '
new( +
(+ ,
), -
;- .
public 

List 
< 
FlowNode 
> 
	FlowNodes #
{ 
get 
{ 
return 

_flowNodes 
;  
}! "
set   
{   

_flowNodes   
=   
value    
;    !
}  " #
}!! 
	protected## 
Flow## 
(## 
string## 
name## 
,## 
string##  &
description##' 2
,##2 3
string##4 :
	createdBy##; D
)##D E
{$$ 
_name%% 
=%% 
name%% 
;%% 
_description&& 
=&& 
description&& "
;&&" #

_createdBy'' 
='' 
	createdBy'' 
;'' 

_createdOn(( 
=(( 
DateTime(( 
.(( 
Now(( !
;((! "
_status)) 
=)) 

StatusType)) 
.)) 
Draft)) "
;))" #
_paused** 
=** 
false** 
;** 
}++ 
public-- 

List-- 
<-- 
FlowNode-- 
>-- 
GetFlowNodes-- &
(--& '
)--' (
=>--) +

_flowNodes--, 6
;--6 7
public// 

void// 
AddFlowNode// 
(// 
FlowNode// $
flowNode//% -
)//- .
{00 

_flowNodes11 
.11 
Add11 
(11 
flowNode11 
)11  
;11  !

_flowNodes22 
=22 

_flowNodes22 
.22  
OrderBy22  '
(22' (
e22( )
=>22* ,
e22- .
.22. /
Order22/ 4
)224 5
.225 6
ToList226 <
(22< =
)22= >
;22> ?
}33 
public55 

void55 
RemoveFlowNode55 
(55 
FlowNode55 '
flowNode55( 0
)550 1
{66 

_flowNodes77 
.77 
Remove77 
(77 
flowNode77 "
)77" #
;77# $
}99 
public;; 

string;; 
GetName;; 
(;; 
);; 
=>;; 
_name;; $
;;;$ %
public== 

string== 
GetDescription==  
(==  !
)==! "
=>==# %
_description==& 2
;==2 3
public?? 

string?? 
GetCreatedBy?? 
(?? 
)??  
=>??! #

_createdBy??$ .
;??. /
publicAA 

DateTimeAA 
GetCreatedOnAA  
(AA  !
)AA! "
=>AA# %

_createdOnAA& 0
;AA0 1
publicCC 


StatusTypeCC 
	GetStatusCC 
(CC  
)CC  !
=>CC" $
_statusCC% ,
;CC, -
publicEE 

boolEE 
IsPausedEE 
(EE 
)EE 
=>EE 
_pausedEE %
;EE% &
publicGG 

voidGG 
TogglePausedGG 
(GG 
)GG 
=>GG !
_pausedGG" )
=GG* +
!GG, -
_pausedGG- 4
;GG4 5
privateII 
FlowNodeII 
GetCurrentNodeII #
(II# $
)II$ %
{JJ 
FlowNodeKK 
flowKK 
=KK 
CreateFlowNodeKK &
(KK& '
	NodeTypesKK' 0
.KK0 1
TitleKK1 6
)KK6 7
;KK7 8
ifMM 

(MM 

_flowNodesMM 
.MM 
CountMM 
==MM 
$numMM  !
)MM! "
{NN 	
flowOO 
.OO 
	FirstNodeOO 
=OO 
trueOO !
;OO! "
}PP 	
returnRR 
flowRR 
;RR 
}SS 
publicVV 

staticVV 
FlowNodeVV 
CreateFlowNodeVV )
(VV) *
	NodeTypesVV* 3
nodeTypeVV4 <
)VV< =
{WW 
FlowNodeXX 
newNodeXX 
;XX 
switchYY 
(YY 
nodeTypeYY 
)YY 
{ZZ 	
case[[ 
	NodeTypes[[ 
.[[ 
Question[[ #
:[[# $
newNode\\ 
=\\ 
new\\ 
Question\\ &
(\\& '
)\\' (
;\\( )
break]] 
;]] 
case^^ 
	NodeTypes^^ 
.^^ 
Information^^ &
:^^& '
newNode__ 
=__ 
new__ 
Information__ )
(__) *
)__* +
;__+ ,
break`` 
;`` 
caseaa 
	NodeTypesaa 
.aa 
Titleaa  
:aa  !
newNodebb 
=bb 
newbb 
Titlebb #
(bb# $
)bb$ %
;bb% &
breakcc 
;cc 
defaultdd 
:dd 
throwee 
newee 
ArgumentExceptionee +
(ee+ ,
$stree, E
)eeE F
;eeF G
}ff 	
returnhh 
newNodehh 
;hh 
}ii 
publickk 

voidkk 
SetNamekk 
(kk 
stringkk 
newNamekk &
)kk& '
{ll 
_namemm 
=mm 
newNamemm 
;mm 
}nn 
publicpp 

voidpp 
SetDescriptionpp 
(pp 
stringpp %
newDescriptionpp& 4
)pp4 5
{qq 
_descriptionrr 
=rr 
newDescriptionrr %
;rr% &
}ss 
publicuu 

voiduu 
AddParticipantuu 
(uu 
Participationuu ,
participantuu- 8
)uu8 9
{vv 
_participantsww 
.ww 
Addww 
(ww 
participantww %
)ww% &
;ww& '
}xx 
public{{ 

void{{ 1
%GetAndMoveToNextNodeForSelectedAnswer{{ 5
({{5 6
){{6 7
{|| 
FlowNode}} 
currentNode}} 
=}} 
GetCurrentNode}} -
(}}- .
)}}. /
;}}/ 0
if 

( 
currentNode 
is 
Question #
questionNode$ 0
)0 1
{
ÄÄ 	
List
ÇÇ 
<
ÇÇ 
AnswerOption
ÇÇ 
>
ÇÇ 

allAnswers
ÇÇ )
=
ÇÇ* +
new
ÇÇ, /
List
ÇÇ0 4
<
ÇÇ4 5
AnswerOption
ÇÇ5 A
>
ÇÇA B
(
ÇÇB C
)
ÇÇC D
;
ÇÇD E
foreach
ÉÉ 
(
ÉÉ 
Participation
ÉÉ "
participant
ÉÉ# .
in
ÉÉ/ 1
_participants
ÉÉ2 ?
)
ÉÉ? @
{
ÑÑ 
}
ãã 
AnswerOption
éé "
majorityAnswerOption
éé -
=
éé. /
GetMajorityAnswer
éé0 A
(
ééA B

allAnswers
ééB L
)
ééL M
;
ééM N
}
ëë 	
else
íí 
{
ìì 	
throw
ïï 
new
ïï '
InvalidOperationException
ïï /
(
ïï/ 0
$str
ïï0 H
)
ïïH I
;
ïïI J
}
ññ 	
}
óó 
private
ôô 
static
ôô 
AnswerOption
ôô 
GetMajorityAnswer
ôô  1
(
ôô1 2
List
ôô2 6
<
ôô6 7
AnswerOption
ôô7 C
>
ôôC D
answers
ôôE L
)
ôôL M
{
öö 

Dictionary
úú 
<
úú 
AnswerOption
úú 
,
úú  
int
úú! $
>
úú$ %
answerCounts
úú& 2
=
úú3 4
new
úú5 8

Dictionary
úú9 C
<
úúC D
AnswerOption
úúD P
,
úúP Q
int
úúR U
>
úúU V
(
úúV W
)
úúW X
;
úúX Y
foreach
ùù 
(
ùù 
AnswerOption
ùù 
answer
ùù $
in
ùù% '
answers
ùù( /
)
ùù/ 0
{
ûû 	
if
üü 
(
üü 
answerCounts
üü 
.
üü 
TryGetValue
üü (
(
üü( )
answer
üü) /
,
üü/ 0
out
üü1 4
var
üü5 8
count
üü9 >
)
üü> ?
)
üü? @
{
†† 
answerCounts
°° 
[
°° 
answer
°° #
]
°°# $
=
°°% &
count
°°' ,
+
°°- .
$num
°°/ 0
;
°°0 1
}
¢¢ 
else
££ 
{
§§ 
answerCounts
•• 
[
•• 
answer
•• #
]
••# $
=
••% &
$num
••' (
;
••( )
}
¶¶ 
}
ßß 	
int
™™ 
maxCount
™™ 
=
™™ 
answerCounts
™™ #
.
™™# $
Max
™™$ '
(
™™' (
kv
™™( *
=>
™™+ -
kv
™™. 0
.
™™0 1
Value
™™1 6
)
™™6 7
;
™™7 8
List
≠≠ 
<
≠≠ 
AnswerOption
≠≠ 
>
≠≠ 
maxCountAnswers
≠≠ *
=
≠≠+ ,
answerCounts
≠≠- 9
.
≠≠9 :
Where
≠≠: ?
(
≠≠? @
kv
≠≠@ B
=>
≠≠C E
kv
≠≠F H
.
≠≠H I
Value
≠≠I N
==
≠≠O Q
maxCount
≠≠R Z
)
≠≠Z [
.
≠≠[ \
Select
≠≠\ b
(
≠≠b c
kv
≠≠c e
=>
≠≠f h
kv
≠≠i k
.
≠≠k l
Key
≠≠l o
)
≠≠o p
.
≠≠p q
ToList
≠≠q w
(
≠≠w x
)
≠≠x y
;
≠≠y z
if
∞∞ 

(
∞∞ 
maxCountAnswers
∞∞ 
.
∞∞ 
Count
∞∞ !
>
∞∞" #
$num
∞∞$ %
)
∞∞% &
{
±± 	
Random
≤≤ 
random
≤≤ 
=
≤≤ 
new
≤≤ 
Random
≤≤  &
(
≤≤& '
)
≤≤' (
;
≤≤( )
int
≥≥ 
randomIndex
≥≥ 
=
≥≥ 
random
≥≥ $
.
≥≥$ %
Next
≥≥% )
(
≥≥) *
maxCountAnswers
≥≥* 9
.
≥≥9 :
Count
≥≥: ?
)
≥≥? @
;
≥≥@ A
return
¥¥ 
maxCountAnswers
¥¥ "
[
¥¥" #
randomIndex
¥¥# .
]
¥¥. /
;
¥¥/ 0
}
µµ 	
return
∏∏ 
maxCountAnswers
∏∏ 
[
∏∏ 
$num
∏∏  
]
∏∏  !
;
∏∏! "
}
ππ 
public
ªª 

void
ªª 
	SetStatus
ªª 
(
ªª 

StatusType
ªª $
	newStatus
ªª% .
)
ªª. /
{
ºº 
_status
ΩΩ 
=
ΩΩ 
	newStatus
ΩΩ 
;
ΩΩ 
}
ææ 
public
¿¿ 

void
¿¿ 
SetCreatedBy
¿¿ 
(
¿¿ 
string
¿¿ #
newCreatedBy
¿¿$ 0
)
¿¿0 1
{
¡¡ 

_createdBy
¬¬ 
=
¬¬ 
newCreatedBy
¬¬ !
;
¬¬! "
}
√√ 
public
≈≈ 

void
≈≈ 
SetCreatedOn
≈≈ 
(
≈≈ 
DateTime
≈≈ %
newCreatedOn
≈≈& 2
)
≈≈2 3
{
∆∆ 

_createdOn
«« 
=
«« 
newCreatedOn
«« !
;
««! "
}
»» 
public
   

void
   
SetParticipants
   
(
    
List
    $
<
  $ %
Participation
  % 2
>
  2 3
newParticipants
  4 C
)
  C D
{
ÀÀ 
_participants
ÃÃ 
=
ÃÃ 
newParticipants
ÃÃ '
;
ÃÃ' (
}
ÕÕ 
public
œœ 

void
œœ 
SetFlowNodes
œœ 
(
œœ 
List
œœ !
<
œœ! "
FlowNode
œœ" *
>
œœ* +
newFlowNodes
œœ, 8
)
œœ8 9
{
–– 

_flowNodes
—— 
=
—— 
newFlowNodes
—— !
;
——! "
}
““ 
public
‘‘ 

List
‘‘ 
<
‘‘ 
Participation
‘‘ 
>
‘‘ 
GetParticipants
‘‘ .
(
‘‘. /
)
‘‘/ 0
=>
‘‘1 3
_participants
‘‘4 A
;
‘‘A B
}’’ Ö
eC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.Domain\Flows\CircularFlow.cs
	namespace 	
Phygital
 
. 
Domain 
. 
Flows 
;  
public 
class 
CircularFlow 
: 
Flow  
{ 
public 

CircularFlow 
( 
string 
name #
,# $
string% +
description, 7
,7 8
string9 ?
	createdBy@ I
)I J
:K L
baseM Q
(Q R
nameR V
,V W
descriptionX c
,c d
	createdBye n
)n o
{ 
} 
} 
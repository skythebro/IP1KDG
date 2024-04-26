¬k
[C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\UsersManager.cs
	namespace 	
Phygital
 
. 
BL 
{ 
public 

class 
UsersManager 
: 
IUsersManager  -
{ 
private		 
readonly		 
UserManager		 $
<		$ %
IdentityUser		% 1
>		1 2
_userManager		3 ?
;		? @
private

 
readonly

 
RoleManager

 $
<

$ %
IdentityRole

% 1
>

1 2
_roleManager

3 ?
;

? @
private 
readonly 
SignInManager &
<& '
IdentityUser' 3
>3 4
_signInManager5 C
;C D
private 
readonly  
IHttpContextAccessor - 
_httpContextAccessor. B
;B C
private 
readonly 
ILookupNormalizer *
_normalizer+ 6
;6 7
public 
UsersManager 
( 
UserManager '
<' (
IdentityUser( 4
>4 5
userManager6 A
,A B
RoleManagerC N
<N O
IdentityRoleO [
>[ \
roleManager] h
,h i
SignInManager 
< 
IdentityUser &
>& '
signInManager( 5
,5 6 
IHttpContextAccessor6 J
httpContextAccessorK ^
,^ _
ILookupNormalizer` q

normalizerr |
)| }
{ 	
_userManager 
= 
userManager &
;& '
_roleManager 
= 
roleManager &
;& '
_signInManager 
= 
signInManager *
;* + 
_httpContextAccessor  
=! "
httpContextAccessor# 6
;6 7
_normalizer 
= 

normalizer $
;$ %
} 	
public 
async 
Task 
< 
bool 
> 
RegisterUser  ,
(, -
string- 3
userName4 <
,< =
string> D
passwordE M
,M N
stringO U
emailV [
,[ \
string] c
roled h
,h i
boolj n
seedingo v
=w x
falsey ~
,~ 
bool
Ä Ñ

autoVerify
Ö è
=
ê ë
false
í ó
)
ó ò
{ 	
var 
	userExist 
= 
await !
_userManager" .
.. /
FindByNameAsync/ >
(> ?
userName? G
)G H
;H I
if 
( 
	userExist 
!= 
null !
)! "
{ 
return 
false 
; 
} 
var!! 

userExist2!! 
=!! 
await!! "
_userManager!!# /
.!!/ 0
FindByEmailAsync!!0 @
(!!@ A
email!!A F
)!!F G
;!!G H
if"" 
("" 

userExist2"" 
!="" 
null"" "
)""" #
{## 
return$$ 
false$$ 
;$$ 
}%% 
IdentityUser'' 
account''  
;''  !
switch(( 
((( 
role(( 
)(( 
{)) 
case** 
$str** &
:**& '
account++ 
=++ 
new++ !
PlatformManager++" 1
{,, 
Email-- 
=-- 
email--  %
,--% &
NormalizedEmail.. '
=..( )
_normalizer..* 5
...5 6
NormalizeEmail..6 D
(..D E
email..E J
)..J K
,..K L
UserName//  
=//! "
userName//# +
,//+ ,
NormalizedUserName00 *
=00+ ,
_normalizer00- 8
.008 9
NormalizeName009 F
(00F G
userName00G O
)00O P
,00P Q
SecurityStamp11 %
=11& '
Guid11( ,
.11, -
NewGuid11- 4
(114 5
)115 6
.116 7
ToString117 ?
(11? @
)11@ A
,11A B
EmailConfirmed22 &
=22' (

autoVerify22) 3
,223 4 
PhoneNumberConfirmed33 ,
=33- .
true33/ 3
}44 
;44 
break55 
;55 
case66 
$str66 
:66 
account77 
=77 
new77 !
Manager77" )
{88 
Email99 
=99 
email99  %
,99% &
NormalizedEmail:: '
=::( )
_normalizer::* 5
.::5 6
NormalizeEmail::6 D
(::D E
email::E J
)::J K
,::K L
UserName;;  
=;;! "
userName;;# +
,;;+ ,
NormalizedUserName<< *
=<<+ ,
_normalizer<<- 8
.<<8 9
NormalizeName<<9 F
(<<F G
userName<<G O
)<<O P
,<<P Q
SecurityStamp== %
===& '
Guid==( ,
.==, -
NewGuid==- 4
(==4 5
)==5 6
.==6 7
ToString==7 ?
(==? @
)==@ A
,==A B
EmailConfirmed>> &
=>>' (

autoVerify>>) 3
,>>3 4 
PhoneNumberConfirmed?? ,
=??- .
true??/ 3
}@@ 
;@@ 
breakAA 
;AA 
caseBB 
$strBB 
:BB 
accountCC 
=CC 
newCC !
GuideCC" '
{DD 
EmailEE 
=EE 
emailEE  %
,EE% &
NormalizedEmailFF '
=FF( )
_normalizerFF* 5
.FF5 6
NormalizeEmailFF6 D
(FFD E
emailFFE J
)FFJ K
,FFK L
UserNameGG  
=GG! "
userNameGG# +
,GG+ ,
NormalizedUserNameHH *
=HH+ ,
_normalizerHH- 8
.HH8 9
NormalizeNameHH9 F
(HHF G
userNameHHG O
)HHO P
,HHP Q
SecurityStampII %
=II& '
GuidII( ,
.II, -
NewGuidII- 4
(II4 5
)II5 6
.II6 7
ToStringII7 ?
(II? @
)II@ A
,IIA B
EmailConfirmedJJ &
=JJ' (

autoVerifyJJ) 3
,JJ3 4 
PhoneNumberConfirmedKK ,
=KK- .
trueKK/ 3
}LL 
;LL 
breakMM 
;MM 
defaultNN 
:NN 
accountOO 
=OO 
newOO !
UserOO" &
{PP 
EmailQQ 
=QQ 
emailQQ  %
,QQ% &
NormalizedEmailRR '
=RR( )
_normalizerRR* 5
.RR5 6
NormalizeEmailRR6 D
(RRD E
emailRRE J
)RRJ K
,RRK L
UserNameSS  
=SS! "
userNameSS# +
,SS+ ,
NormalizedUserNameTT *
=TT+ ,
_normalizerTT- 8
.TT8 9
NormalizeNameTT9 F
(TTF G
userNameTTG O
)TTO P
,TTP Q
SecurityStampUU %
=UU& '
GuidUU( ,
.UU, -
NewGuidUU- 4
(UU4 5
)UU5 6
.UU6 7
ToStringUU7 ?
(UU? @
)UU@ A
,UUA B
EmailConfirmedVV &
=VV' (

autoVerifyVV) 3
,VV3 4 
PhoneNumberConfirmedWW ,
=WW- .
trueWW/ 3
}XX 
;XX 
breakYY 
;YY 
}ZZ 
var\\ 
result\\ 
=\\ 
await\\ 
_userManager\\ +
.\\+ ,
CreateAsync\\, 7
(\\7 8
account\\8 ?
,\\? @
password\\A I
)\\I J
;\\J K
if]] 
(]] 
!]] 
result]] 
.]] 
	Succeeded]] !
)]]! "
{^^ 
return__ 
false__ 
;__ 
}`` 
ifbb 
(bb 
!bb 
awaitbb 
_roleManagerbb #
.bb# $
RoleExistsAsyncbb$ 3
(bb3 4
rolebb4 8
)bb8 9
)bb9 :
{cc 
awaitdd 
_roleManagerdd "
.dd" #
CreateAsyncdd# .
(dd. /
newdd/ 2
IdentityRoledd3 ?
(dd? @
roledd@ D
)ddD E
)ddE F
;ddF G
}ee 
awaitgg 
_userManagergg 
.gg 
AddToRoleAsyncgg -
(gg- .
accountgg. 5
,gg5 6
rolegg7 ;
)gg; <
;gg< =
ifii 
(ii 
!ii 
seedingii 
)ii 
{jj 
awaitkk 
_signInManagerkk $
.kk$ %
SignInAsynckk% 0
(kk0 1
accountkk1 8
,kk8 9
isPersistentkk: F
:kkF G
falsekkH M
)kkM N
;kkN O
}ll 
returnnn 
truenn 
;nn 
}oo 	
publicqq 
asyncqq 
Taskqq 
Logoutqq  
(qq  !
)qq! "
{rr 	
awaitss 
_signInManagerss  
.ss  !
SignOutAsyncss! -
(ss- .
)ss. /
;ss/ 0
}tt 	
publicvv 
asyncvv 
Taskvv 
<vv 
stringvv  
>vv  !
Loginvv" '
(vv' (
stringvv( .
usernamevv/ 7
,vv7 8
stringvv9 ?
passwordvv@ H
)vvH I
{ww 	
varxx 
userxx 
=xx 
awaitxx 
_userManagerxx )
.xx) *
FindByNameAsyncxx* 9
(xx9 :
usernamexx: B
)xxB C
;xxC D
ifzz 
(zz 
userzz 
==zz 
nullzz 
)zz 
{{{ 
user|| 
=|| 
await|| 
_userManager|| )
.||) *
FindByEmailAsync||* :
(||: ;
username||; C
)||C D
;||D E
}}} 
if 
( 
user 
== 
null 
) 
{
ÄÄ 
return
ÅÅ 
$str
ÅÅ (
;
ÅÅ( )
}
ÇÇ 
if
ÑÑ 
(
ÑÑ 
!
ÑÑ 
await
ÑÑ 
_userManager
ÑÑ #
.
ÑÑ# $ 
CheckPasswordAsync
ÑÑ$ 6
(
ÑÑ6 7
user
ÑÑ7 ;
,
ÑÑ; <
password
ÑÑ= E
)
ÑÑE F
)
ÑÑF G
{
ÖÖ 
return
ÜÜ 
$str
ÜÜ *
;
ÜÜ* +
}
áá 
var
ââ 

signInUser
ââ 
=
ââ 
await
ââ "
_signInManager
ââ# 1
.
ââ1 2!
PasswordSignInAsync
ââ2 E
(
ââE F
user
ââF J
,
ââJ K
password
ââL T
,
ââT U
false
ââV [
,
ââ[ \
true
ââ] a
)
ââa b
;
ââb c
if
ãã 
(
ãã 
!
ãã 

signInUser
ãã 
.
ãã 
	Succeeded
ãã %
)
ãã% &
{
åå 
return
çç 
$str
çç +
;
çç+ ,
}
éé 
return
êê 
$str
êê 
;
êê 
}
íí 	
public
îî 
async
îî 
Task
îî 
<
îî 
string
îî  
>
îî  !!
GetCurrentUserAsync
îî" 5
(
îî5 6
)
îî6 7
{
ïï 	
var
ññ 
users
ññ 
=
ññ 
await
ññ 
_userManager
ññ *
.
ññ* +!
GetUsersInRoleAsync
ññ+ >
(
ññ> ?
$str
ññ? F
)
ññF G
;
ññG H
var
óó 
user
óó 
=
óó 
users
óó 
.
óó 
FirstOrDefault
óó +
(
óó+ ,
)
óó, -
;
óó- .
if
òò 
(
òò 
user
òò 
!=
òò 
null
òò 
)
òò 
{
ôô 
return
õõ 
user
õõ 
.
õõ 
UserName
õõ $
;
õõ$ %
}
úú 
else
ùù 
{
ûû 
return
üü 
null
üü 
;
üü 
}
†† 
}
°° 	
public
££ 
async
££ 
Task
££ 
<
££ 
string
££  
>
££  !!
GetCurrentRoleAsync
££" 5
(
££5 6
)
££6 7
{
§§ 	
var
•• 
user
•• 
=
•• 
await
•• 
_userManager
•• )
.
••) *
GetUserAsync
••* 6
(
••6 7"
_httpContextAccessor
••7 K
.
••K L
HttpContext
••L W
.
••W X
User
••X \
)
••\ ]
;
••] ^
if
¶¶ 
(
¶¶ 
user
¶¶ 
!=
¶¶ 
null
¶¶ 
)
¶¶ 
{
ßß 
var
®® 
roles
®® 
=
®® 
await
®® !
_userManager
®®" .
.
®®. /
GetRolesAsync
®®/ <
(
®®< =
user
®®= A
)
®®A B
;
®®B C
return
©© 
roles
©© 
.
©© 
FirstOrDefault
©© +
(
©©+ ,
)
©©, -
;
©©- .
}
™™ 
else
´´ 
{
¨¨ 
return
≠≠ 
null
≠≠ 
;
≠≠ 
}
ÆÆ 
}
ØØ 	
}
≤≤ 
}≥≥ Ò	
YC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\UnitOfWork.cs
	namespace 	
Phygital
 
. 
BL 
; 
public 
class 

UnitOfWork 
{ 
private 
readonly 
FlowDbContext "

_dbContext# -
;- .
public		 


UnitOfWork		 
(		 
FlowDbContext		 #
	dbContext		$ -
)		- .
{

 

_dbContext 
= 
	dbContext 
; 
} 
public 

void 
BeginTransaction  
(  !
)! "
{ 

_dbContext 
. 
Database 
. 
BeginTransaction ,
(, -
)- .
;. /
} 
public 

void 
Commit 
( 
) 
{ 

_dbContext 
. 
SaveChanges 
( 
)  
;  !

_dbContext   
.   
Database   
.   
CommitTransaction   -
(  - .
)  . /
;  / 0
}!! 
}"" Ü
[C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\ThemeManager.cs
	namespace 	
Phygital
 
. 
BL 
; 
public 
class 
ThemeManager 
: 
IThemeManager (
{ 
private		 
readonly		 
IThemeRepository		 %
_repo		& +
;		+ ,
public 

ThemeManager 
( 
IThemeRepository (
repo) -
)- .
{ 
_repo 
= 
repo 
; 
} 
public 

Theme 
GetTheme 
( 
int 
id  
)  !
{ 
return 
_repo 
. 
	ReadTheme 
( 
id !
)! "
;" #
} 
public 

IEnumerable 
< 
Theme 
> 
GetAllThemes *
(* +
)+ ,
{ 
return 
_repo 
. 
ReadAllThemes "
(" #
)# $
;$ %
} 
public 

void 
AddTheme 
( 
Theme 
theme $
)$ %
{ 
_repo 
. 
CreateTheme 
( 
theme 
)  
;  !
}   
public&& 

SubTheme&& 
GetSubTheme&& 
(&&  
int&&  #
id&&$ &
)&&& '
{'' 
return(( 
_repo(( 
.(( 
ReadSubTheme(( !
(((! "
id((" $
)(($ %
;((% &
})) 
public++ 

Task++ 
<++ 
IEnumerable++ 
<++ 
SubTheme++ $
>++$ %
>++% &
GetAllSubThemes++' 6
(++6 7
)++7 8
{,, 
return-- 
_repo-- 
.-- 
ReadAllSubThemes-- %
(--% &
)--& '
;--' (
}// 
public11 

void11 
AddSubTheme11 
(11 
SubTheme11 $
subTheme11% -
)11- .
{22 
_repo33 
.33 
CreateSubTheme33 
(33 
subTheme33 %
)33% &
;33& '
}44 
public66 

void66 
ChangeSubTheme66 
(66 
SubTheme66 '
subTheme66( 0
)660 1
{77 
_repo88 
.88 
UpdateSubTheme88 
(88 
subTheme88 %
)88% &
;88& '
}99 
public;; 

void;; 
DeleteSubTheme;; 
(;; 
SubTheme;; '
subTheme;;( 0
);;0 1
{<< 
_repo== 
.== 
RemoveSubTheme== 
(== 
subTheme== %
)==% &
;==& '
}>> 
}AA Ñ
\C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\IUsersManager.cs
	namespace 	
Phygital
 
. 
BL 
; 
public 
	interface 
IUsersManager 
{ 
Task 
< 	
bool	 
> 
RegisterUser 
( 
string "
userName# +
,+ ,
string- 3
password4 <
,< =
string> D
emailE J
,J K
stringL R
roleS W
,W X
boolY ]
seeding^ e
=f g
falseh m
,m n
boolo s

autoVerifyt ~
=	 Ä
false
Å Ü
)
Ü á
;
á à
Task 
Logout	 
( 
) 
; 
Task 
< 	
string	 
> 
Login 
( 
string 
username &
,& '
string( .
password/ 7
)7 8
;8 9
Task		 
<		 	
string			 
>		 
GetCurrentUserAsync		 $
(		$ %
)		% &
;		& '
Task 
< 	
string	 
> 
GetCurrentRoleAsync $
($ %
)% &
;& '
} ˙
\C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\IThemeManager.cs
	namespace 	
Phygital
 
. 
BL 
; 
public 
	interface 
IThemeManager 
{ 
public

 

Theme

 
GetTheme

 
(

 
int

 
id

  
)

  !
;

! "
public 

IEnumerable 
< 
Theme 
> 
GetAllThemes *
(* +
)+ ,
;, -
public 

void 
AddTheme 
( 
Theme 
theme $
)$ %
;% &
public 

SubTheme 
GetSubTheme 
(  
int  #
id$ &
)& '
;' (
Task 
< 	
IEnumerable	 
< 
SubTheme 
> 
> 
GetAllSubThemes  /
(/ 0
)0 1
;1 2
public 

void 
AddSubTheme 
( 
SubTheme $
subTheme% -
)- .
;. /
public 

void 
ChangeSubTheme 
( 
SubTheme '
subTheme( 0
)0 1
;1 2
public 

void 
DeleteSubTheme 
( 
SubTheme '
subTheme( 0
)0 1
;1 2
} ∆)
[C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\IFlowManager.cs
	namespace 	
Phygital
 
. 
BL 
; 
public 
	interface 
IFlowManager 
{ 
public 

Flow 
GetFlow 
( 
int 
id 
) 
;  
public 

IEnumerable 
< 
Flow 
> 
GetAllFlows (
(( )
)) *
;* +
public 

void 
AddFlow 
( 
Flow 
flow !
)! "
;" #
public 

void 

ChangeFlow 
( 
Flow 
flow  $
)$ %
;% &
Note 
GetNote	 
( 
int 
id 
) 
; 
IEnumerable 
< 
Note 
> 
GetAllNotes !
(! "
)" #
;# $
void 
AddNote	 
( 
string 
text 
, 
FlowNode &
flowNode' /
,/ 0
IdentityUser1 =
user> B
)B C
;C D
void 

ChangeNote	 
( 
int 
id 
, 
string "
text# '
)' (
;( )
Question 
GetQuestion 
( 
int 
id 
)  
;  !
IEnumerable   
<   
Question   
>   
GetAllQuestions   )
(  ) *
)  * +
;  + ,
void"" 
AddQuestion""	 
("" 
QuestionType"" !
type""" &
)""& '
;""' (
AnswerOption(( 
GetAnswerOption((  
(((  !
int((! $
id((% '
)((' (
;((( )
IEnumerable)) 
<)) 
AnswerOption)) 
>)) 
GetAllAnswerOptions)) 1
())1 2
)))2 3
;))3 4
void** 
AddAnswerOption**	 
(** 
string** 
answer**  &
)**& '
;**' (
Information00 
GetInformation00 
(00 
int00 "
id00# %
)00% &
;00& '
IEnumerable11 
<11 
Information11 
>11 
GetAllInformation11 .
(11. /
)11/ 0
;110 1
void33 
AddInformation33	 
(33 
string33 
text33 #
)33# $
;33$ %
FlowNode99 
GetFlowNode99 
(99 
int99 
?99 
id99  
)99  !
;99! "
IEnumerable:: 
<:: 
FlowNode:: 
>:: 
GetAllFlowNodes:: )
(::) *
)::* +
;::+ ,
void;; 
AddFlowNode;;	 
(;; 
	NodeTypes;; 
type;; #
);;# $
;;;$ %
ParticipationAA 
GetParticipationAA "
(AA" #
intAA# &
idAA' )
)AA) *
;AA* +
IEnumerableBB 
<BB 
ParticipationBB 
>BB  
GetAllParticipationsBB 3
(BB3 4
)BB4 5
;BB5 6
voidDD 
AddParticipationDD	 
(DD 
ParticipationDD '
participationDD( 5
)DD5 6
;DD6 7
voidFF 
ChangeParticipationFF	 
(FF 
ParticipationFF *
participationFF+ 8
)FF8 9
;FF9 :'
ParticipationQuestionAnswerLL *
GetParticipationQuestionAnswerLL  >
(LL> ?
intLL? B
idLLC E
)LLE F
;LLF G
IEnumerableNN 
<NN '
ParticipationQuestionAnswerNN +
>NN+ ,.
"GetAllParticipationQuestionAnswersNN- O
(NNO P
)NNP Q
;NNQ R
voidPP *
AddParticipationQuestionAnswerPP	 '
(PP' ('
ParticipationQuestionAnswerPP( C'
participationQuestionAnswerPPD _
)PP_ `
;PP` a
voidRR -
!ChangeParticipationQuestionAnswerRR	 *
(RR* +'
ParticipationQuestionAnswerRR+ F'
participationQuestionAnswerRRG b
)RRb c
;RRc d-
!ParticipationQuestionAnswerOptionXX %0
$GetParticipationQuestionAnswerOptionXX& J
(XXJ K
intXXK N
idXXO Q
)XXQ R
;XXR S
IEnumerableYY 
<YY -
!ParticipationQuestionAnswerOptionYY 1
>YY1 24
(GetAllParticipationQuestionAnswerOptionsYY3 [
(YY[ \
)YY\ ]
;YY] ^
void[[ 0
$AddParticipationQuestionAnswerOption[[	 -
([[- .-
!ParticipationQuestionAnswerOption[[. O-
!participationQuestionAnswerOption[[P q
)[[q r
;[[r s
void]] 3
'ChangeParticipationQuestionAnswerOption]]	 0
(]]0 1-
!ParticipationQuestionAnswerOption]]1 R-
!participationQuestionAnswerOption]]S t
)]]t u
;]]u v
}`` Ö
[C:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\IEmailSender.cs
	namespace 	
Phygital
 
. 
BL 
; 
public 
	interface 
IEmailSender 
{ 
Task 
SendEmailAsync	 
( 
string 
email $
,$ %
string& ,
subject- 4
,4 5
string6 <
message= D
)D E
;E F
} ¸p
ZC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\FlowManager.cs
	namespace 	
Phygital
 
. 
BL 
; 
public		 
class		 
FlowManager		 
:		 
IFlowManager		 '
{

 
private 
readonly 
IFlowNodeRepository (
_repo) .
;. /
public 

FlowManager 
( 
IFlowNodeRepository *
repo+ /
)/ 0
{ 
_repo 
= 
repo 
; 
} 
public 

Flow 
GetFlow 
( 
int 
id 
) 
{ 
return 
_repo 
. 
ReadFlow 
( 
id  
)  !
;! "
} 
public 

IEnumerable 
< 
Flow 
> 
GetAllFlows (
(( )
)) *
{ 
return 
_repo 
. 
ReadAllFlows !
(! "
)" #
;# $
} 
public 

void 
AddFlow 
( 
Flow 
flow !
)! "
{ 
_repo 
. 

CreateFlow 
( 
flow 
) 
; 
} 
public   

void   

ChangeFlow   
(   
Flow   
flow    $
)  $ %
{!! 
_repo"" 
."" 

UpdateFlow"" 
("" 
flow"" 
)"" 
;"" 
}## 
public%% 

Note%% 
GetNote%% 
(%% 
int%% 
id%% 
)%% 
{&& 
return'' 
_repo'' 
.'' 
ReadNote'' 
('' 
id''  
)''  !
;''! "
}(( 
public** 

IEnumerable** 
<** 
Note** 
>** 
GetAllNotes** (
(**( )
)**) *
{++ 
return,, 
_repo,, 
.,, 
ReadAllNotes,, !
(,,! "
),," #
;,,# $
}-- 
public// 

void// 
AddNote// 
(// 
string// 
text// #
,//# $
FlowNode//% -
flowNode//. 6
,//6 7
IdentityUser//8 D
user//E I
)//I J
{00 
DateTime11 
now11 
=11 
DateTime11 
.11  
Now11  #
;11# $
DateTime22 "
nowWithoutMilliseconds22 '
=22( )
new22* -
DateTime22. 6
(226 7
now227 :
.22: ;
Year22; ?
,22? @
now22A D
.22D E
Month22E J
,22J K
now22L O
.22O P
Day22P S
,22S T
now22U X
.22X Y
Hour22Y ]
,22] ^
now22_ b
.22b c
Minute22c i
,22i j
now22k n
.22n o
Second22o u
)22u v
;22v w
_repo33 
.33 

CreateNote33 
(33 
new33 
Note33 !
(33! "
)33" #
{44 	
_text55 
=55 
text55 
,55 
_time66 
=66 "
nowWithoutMilliseconds66 *
,66* +
	_flowNode77 
=77 
flowNode77  
,77  !
guide88 
=88 
(88 
Guide88 
)88 
user88 
}:: 	
)::	 

;::
 
};; 
public== 

void== 

ChangeNote== 
(== 
int== 
id== !
,==! "
string==# )
text==* .
)==. /
{>> 
Note?? 
note?? 
=?? 
_repo?? 
.?? 
ReadNote?? "
(??" #
id??# %
)??% &
;??& '
note@@ 
.@@ 
_text@@ 
=@@ 
text@@ 
;@@ 
_repoAA 
.AA 

UpdateNoteAA 
(AA 
noteAA 
)AA 
;AA 
}BB 
publicDD 

QuestionDD 
GetQuestionDD 
(DD  
intDD  #
idDD$ &
)DD& '
{EE 
returnFF 
_repoFF 
.FF 
ReadQuestionFF !
(FF! "
idFF" $
)FF$ %
;FF% &
}GG 
publicII 

IEnumerableII 
<II 
QuestionII 
>II  
GetAllQuestionsII! 0
(II0 1
)II1 2
{JJ 
returnKK 
_repoKK 
.KK 
ReadAllQuestionsKK %
(KK% &
)KK& '
;KK' (
}LL 
publicNN 

voidNN 
AddQuestionNN 
(NN 
QuestionTypeNN (
typeNN) -
)NN- .
{OO 
_repoPP 
.PP 
CreateQuestionPP 
(PP 
newPP  
QuestionPP! )
(PP) *
typePP* .
)PP. /
)PP/ 0
;PP0 1
}QQ 
publicSS 

AnswerOptionSS 
GetAnswerOptionSS '
(SS' (
intSS( +
idSS, .
)SS. /
{TT 
returnUU 
_repoUU 
.UU 
ReadAnswerOptionUU %
(UU% &
idUU& (
)UU( )
;UU) *
}VV 
publicXX 

IEnumerableXX 
<XX 
AnswerOptionXX #
>XX# $
GetAllAnswerOptionsXX% 8
(XX8 9
)XX9 :
{YY 
returnZZ 
_repoZZ 
.ZZ  
ReadAllAnswerOptionsZZ )
(ZZ) *
)ZZ* +
;ZZ+ ,
}[[ 
public]] 

void]] 
AddAnswerOption]] 
(]]  
string]]  &
answer]]' -
)]]- .
{^^ 
_repo__ 
.__ 
CreateAnswerOption__  
(__  !
new__! $
AnswerOption__% 1
(__1 2
answer__2 8
)__8 9
)__9 :
;__: ;
}`` 
publicbb 

Informationbb 
GetInformationbb %
(bb% &
intbb& )
idbb* ,
)bb, -
{cc 
returndd 
_repodd 
.dd 
ReadInformationdd $
(dd$ %
iddd% '
)dd' (
;dd( )
}ee 
publicgg 

IEnumerablegg 
<gg 
Informationgg "
>gg" #
GetAllInformationgg$ 5
(gg5 6
)gg6 7
{hh 
returnii 
_repoii 
.ii 
ReadAllInformationii '
(ii' (
)ii( )
;ii) *
}jj 
publicll 

voidll 
AddInformationll 
(ll 
stringll %
textll& *
)ll* +
{mm 
_reponn 
.nn 
CreateInformationnn 
(nn  
newnn  #
Informationnn$ /
(nn/ 0
textnn0 4
)nn4 5
)nn5 6
;nn6 7
}oo 
publicqq 

FlowNodeqq 
GetFlowNodeqq 
(qq  
intqq  #
?qq# $
idqq% '
)qq' (
{rr 
returnss 
_reposs 
.ss 
ReadFlowNodess !
(ss! "
idss" $
)ss$ %
;ss% &
}tt 
publicvv 

IEnumerablevv 
<vv 
FlowNodevv 
>vv  
GetAllFlowNodesvv! 0
(vv0 1
)vv1 2
{ww 
returnxx 
_repoxx 
.xx 
ReadAllFlowNodesxx %
(xx% &
)xx& '
;xx' (
}yy 
public{{ 

void{{ 
AddFlowNode{{ 
({{ 
	NodeTypes{{ %
type{{& *
){{* +
{|| 
switch}} 
(}} 
type}} 
)}} 
{~~ 	
case 
	NodeTypes 
. 
Question #
:# $
_repo
ÄÄ 
.
ÄÄ 
CreateFlowNode
ÄÄ $
(
ÄÄ$ %
new
ÄÄ% (
Question
ÄÄ) 1
(
ÄÄ1 2
)
ÄÄ2 3
)
ÄÄ3 4
;
ÄÄ4 5
break
ÅÅ 
;
ÅÅ 
case
ÇÇ 
	NodeTypes
ÇÇ 
.
ÇÇ 
Information
ÇÇ &
:
ÇÇ& '
_repo
ÉÉ 
.
ÉÉ 
CreateFlowNode
ÉÉ $
(
ÉÉ$ %
new
ÉÉ% (
Information
ÉÉ) 4
(
ÉÉ4 5
)
ÉÉ5 6
)
ÉÉ6 7
;
ÉÉ7 8
break
ÑÑ 
;
ÑÑ 
case
ÖÖ 
	NodeTypes
ÖÖ 
.
ÖÖ 
Title
ÖÖ  
:
ÖÖ  !
_repo
ÜÜ 
.
ÜÜ 
CreateFlowNode
ÜÜ $
(
ÜÜ$ %
new
ÜÜ% (
Title
ÜÜ) .
(
ÜÜ. /
)
ÜÜ/ 0
)
ÜÜ0 1
;
ÜÜ1 2
break
áá 
;
áá 
default
àà 
:
àà 
throw
ââ 
new
ââ )
ArgumentOutOfRangeException
ââ 5
(
ââ5 6
nameof
ââ6 <
(
ââ< =
type
ââ= A
)
ââA B
,
ââB C
type
ââD H
,
ââH I
null
ââJ N
)
ââN O
;
ââO P
}
ää 	
}
ãã 
public
çç 

Participation
çç 
GetParticipation
çç )
(
çç) *
int
çç* -
id
çç. 0
)
çç0 1
{
éé 
return
èè 
_repo
èè 
.
èè 
ReadParticipation
èè &
(
èè& '
id
èè' )
)
èè) *
;
èè* +
}
êê 
public
íí 

IEnumerable
íí 
<
íí 
Participation
íí $
>
íí$ %"
GetAllParticipations
íí& :
(
íí: ;
)
íí; <
{
ìì 
return
îî 
_repo
îî 
.
îî #
ReadAllParticipations
îî *
(
îî* +
)
îî+ ,
;
îî, -
}
ïï 
public
óó 

void
óó 
AddParticipation
óó  
(
óó  !
Participation
óó! .
participation
óó/ <
)
óó< =
{
òò 
_repo
ôô 
.
ôô !
CreateParticipation
ôô !
(
ôô! "
participation
ôô" /
)
ôô/ 0
;
ôô0 1
}
öö 
public
úú 

void
úú !
ChangeParticipation
úú #
(
úú# $
Participation
úú$ 1
participation
úú2 ?
)
úú? @
{
ùù 
_repo
ûû 
.
ûû !
UpdateParticipation
ûû !
(
ûû! "
participation
ûû" /
)
ûû/ 0
;
ûû0 1
}
üü 
public
°° 
)
ParticipationQuestionAnswer
°° &,
GetParticipationQuestionAnswer
°°' E
(
°°E F
int
°°F I
id
°°J L
)
°°L M
{
¢¢ 
return
££ 
_repo
££ 
.
££ -
ReadParticipationQuestionAnswer
££ 4
(
££4 5
id
££5 7
)
££7 8
;
££8 9
}
§§ 
public
¶¶ 

IEnumerable
¶¶ 
<
¶¶ )
ParticipationQuestionAnswer
¶¶ 2
>
¶¶2 30
"GetAllParticipationQuestionAnswers
¶¶4 V
(
¶¶V W
)
¶¶W X
{
ßß 
return
®® 
_repo
®® 
.
®® 1
#ReadAllParticipationQuestionAnswers
®® 8
(
®®8 9
)
®®9 :
;
®®: ;
}
©© 
public
´´ 

void
´´ ,
AddParticipationQuestionAnswer
´´ .
(
´´. /)
ParticipationQuestionAnswer
´´/ J)
participationQuestionAnswer
´´K f
)
´´f g
{
¨¨ 
_repo
≠≠ 
.
≠≠ /
!CreateParticipationQuestionAnswer
≠≠ /
(
≠≠/ 0)
participationQuestionAnswer
≠≠0 K
)
≠≠K L
;
≠≠L M
}
ÆÆ 
public
∞∞ 

void
∞∞ /
!ChangeParticipationQuestionAnswer
∞∞ 1
(
∞∞1 2)
ParticipationQuestionAnswer
∞∞2 M)
participationQuestionAnswer
∞∞N i
)
∞∞i j
{
±± 
_repo
≤≤ 
.
≤≤ /
!UpdateParticipationQuestionAnswer
≤≤ /
(
≤≤/ 0)
participationQuestionAnswer
≤≤0 K
)
≤≤K L
;
≤≤L M
}
≥≥ 
public
µµ 
/
!ParticipationQuestionAnswerOption
µµ ,2
$GetParticipationQuestionAnswerOption
µµ- Q
(
µµQ R
int
µµR U
id
µµV X
)
µµX Y
{
∂∂ 
return
∑∑ 
_repo
∑∑ 
.
∑∑ 3
%ReadParticipationQuestionAnswerOption
∑∑ :
(
∑∑: ;
id
∑∑; =
)
∑∑= >
;
∑∑> ?
}
∏∏ 
public
∫∫ 

IEnumerable
∫∫ 
<
∫∫ /
!ParticipationQuestionAnswerOption
∫∫ 8
>
∫∫8 96
(GetAllParticipationQuestionAnswerOptions
∫∫: b
(
∫∫b c
)
∫∫c d
{
ªª 
return
ºº 
_repo
ºº 
.
ºº 7
)ReadAllParticipationQuestionAnswerOptions
ºº >
(
ºº> ?
)
ºº? @
;
ºº@ A
}
ΩΩ 
public
øø 

void
øø 2
$AddParticipationQuestionAnswerOption
øø 4
(
øø4 5/
!ParticipationQuestionAnswerOption
øø5 V/
!participationQuestionAnswerOption
øøW x
)
øøx y
{
¿¿ 
_repo
¡¡ 
.
¡¡ 5
'CreateParticipationQuestionAnswerOption
¡¡ 5
(
¡¡5 6/
!participationQuestionAnswerOption
¡¡6 W
)
¡¡W X
;
¡¡X Y
}
¬¬ 
public
ƒƒ 

void
ƒƒ 5
'ChangeParticipationQuestionAnswerOption
ƒƒ 7
(
ƒƒ7 8/
!ParticipationQuestionAnswerOption
ƒƒ8 Y/
!participationQuestionAnswerOption
ƒƒZ {
)
ƒƒ{ |
{
≈≈ 
_repo
∆∆ 
.
∆∆ 5
'UpdateParticipationQuestionAnswerOption
∆∆ 5
(
∆∆5 6/
!participationQuestionAnswerOption
∆∆6 W
)
∆∆W X
;
∆∆X Y
}
«« 
}»» ˚
ZC:\Users\lende\OneDrive\Documenten\2022-2023\IP1\Project\dotnet\Phygital.BL\EmailSender.cs
	namespace 	
Phygital
 
. 
BL 
; 
public 
class 
EmailSender 
: 
IEmailSender &
{ 
public 

async 
Task 
SendEmailAsync $
($ %
string% +
email, 1
,1 2
string3 9
subject: A
,A B
stringC I
messageJ Q
)Q R
{		 
var

 
apiKey

 
=

 
$str

 \
;

\ ]
var 
client 
= 
new 
SendGridClient '
(' (
apiKey( .
). /
;/ 0
var 
from 
= 
new 
EmailAddress #
(# $
$str$ D
,D E
$strF O
)O P
;P Q
var 
to 
= 
new 
EmailAddress !
(! "
email" '
)' (
;( )
var 
msg 
= 

MailHelper 
. 
CreateSingleEmail .
(. /
from/ 3
,3 4
to5 7
,7 8
subject9 @
,@ A
$strB D
,D E
messageF M
)M N
;N O
await 
client 
. 
SendEmailAsync #
(# $
msg$ '
)' (
;( )
} 
} 